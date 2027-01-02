var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithImage("pgvector/pgvector", "0.8.7-pg18");
// Aspire places the data volume by the major version in the image tag, which pgvector's tag does not carry; PostgreSQL 18
// keeps its data under /var/lib/postgresql and refuses to start over a mount at the older /var/lib/postgresql/data.
var database = postgres
    .WithVolume(VolumeNameGenerator.Generate(postgres, "data"), "/var/lib/postgresql")
    .AddDatabase("database");
var migrations = builder.AddDotnetProject("migrations", "../MigrationRunner/MigrationRunner.csproj")
    .WithReference(database)
    .WaitFor(database);
// Tenancy, a tenant column: the tenants staff may write for, given to the host. The identity provider's local users
// belong to them.
string[] tenants = ["tenant-a", "tenant-b"];

// Keycloak runs as a plain container, development only (see docs/adr). Its administrator is "admin", with a password
// Aspire generates once and keeps in the AppHost's user secrets; the realm in ./realms is imported on first start.
var keycloakPassword = builder.AddResource(ParameterResourceBuilderExtensions.CreateDefaultPasswordParameter(
    builder,
    "keycloak-password"));
// The identity module's confidential client, fabric-pilot-user-admin, manages a tenant's users through the admin API. Its
// secret is generated once like the password above, kept in the AppHost's user secrets, and substituted into the realm
// import (${FABRIC_PILOT_USER_ADMIN_SECRET} in realm.json), so no secret is committed. Letters and digits only: the value
// lands inside a JSON string. A deployment sets it from its secret store (infra/keycloak-user-admin.md).
var userAdminSecret = builder.AddResource(ParameterResourceBuilderExtensions.CreateDefaultPasswordParameter(
    builder,
    "keycloak-user-admin-secret",
    special: false));
// Its second, read-only client, fabric-pilot-staff-reader, lists the staff role's members for other modules (docs/adr/0053);
// its secret is generated and substituted the same way (${FABRIC_PILOT_STAFF_READER_SECRET}).
var staffReaderSecret = builder.AddResource(ParameterResourceBuilderExtensions.CreateDefaultPasswordParameter(
    builder,
    "keycloak-staff-reader-secret",
    special: false));
var keycloak = builder.AddContainer("keycloak", "quay.io/keycloak/keycloak", "26.6")
    .WithArgs("start-dev", "--import-realm")
    .WithEnvironment("KC_BOOTSTRAP_ADMIN_USERNAME", "admin")
    .WithEnvironment("KC_BOOTSTRAP_ADMIN_PASSWORD", keycloakPassword)
    .WithEnvironment("KC_HEALTH_ENABLED", "true")
    // Not KC_-prefixed: Keycloak reads those as its own options.
    .WithEnvironment("FABRIC_PILOT_USER_ADMIN_SECRET", userAdminSecret)
    .WithEnvironment("FABRIC_PILOT_STAFF_READER_SECRET", staffReaderSecret)
    .WithHttpEndpoint(port: 8080, targetPort: 8080)
    .WithHttpEndpoint(targetPort: 9000, name: "management")
    .WithHttpHealthCheck("/health/ready", endpointName: "management")
    .WithBindMount("./realms", "/opt/keycloak/data/import", isReadOnly: true);
keycloak.WithVolume(VolumeNameGenerator.Generate(keycloak, "data"), "/opt/keycloak/data");

IResourceBuilder<ContainerResource>? mailpit = null;
if (builder.ExecutionContext.IsRunMode)
{
    // Keycloak's email (verification, reset password) lands in Mailpit, whose inbox is http://localhost:8025; the realm points SMTP at it.
    mailpit = builder.AddContainer("mailpit", "axllent/mailpit", "v1.33")
        .WithHttpEndpoint(port: 8025, targetPort: 8025)
        .WithEndpoint(targetPort: 1025, name: "smtp")
        .WithHttpHealthCheck("/livez");
    keycloak.WaitFor(mailpit);
}
// Blob storage for documents and ticket attachments: Azurite in a container locally, an Azure Storage account deployed.
// Its files live in a volume, as the database's rows do, so a restart keeps a ticket and its attachments together.
var blobs = builder.AddAzureStorage("storage")
    .RunAsEmulator(azurite => azurite.WithDataVolume())
    .AddBlobs("blobs");
// The MigrationRunner moves blobs as well as rows: attachments stored before their names carried the tenant.
migrations.WithReference(blobs).WaitFor(blobs);
var messaging = builder.AddRabbitMQ("messaging")
    .WithManagementPlugin()
    .WithDataVolume();
// Models deployed in your own Azure OpenAI resource, through its OpenAI v1 endpoint; nothing is provisioned. The endpoint
// (https://<resource>.openai.azure.com) has no default, the key is a secret (dotnet user-secrets set
// Parameters:azure-openai-api-key ...), and the deployment must name one in that resource (gpt-5 for harder questions).
var azureOpenAIEndpoint = builder.AddParameter("azure-openai-endpoint");
var azureOpenAIDeployment = builder.AddParameter("azure-openai-deployment", "gpt-5-mini", publishValueAsDefault: true);
var azureOpenAIApiKey = builder.AddParameter("azure-openai-api-key", secret: true);
// The embedding deployment must name one in that resource: text-embedding-3-small (1536 dimensions) by default. A model
// of another size needs vector tables of that size.
var azureOpenAIEmbeddingDeployment = builder.AddParameter(
    "azure-openai-embedding-deployment",
    "text-embedding-3-small",
    publishValueAsDefault: true);

var host = builder.AddDotnetProject("host", "../Host/Host.csproj")
    .WithHttpHealthCheck("/health")
    .WaitForCompletion(migrations)
    .WithTenants(tenants)
    .WithReference(database)
    .WaitFor(database)
    .WithReference(keycloak.GetEndpoint("http"))
    .WaitFor(keycloak)
    .WithEnvironment(
        "Authentication__Authority",
        ReferenceExpression.Create($"{keycloak.GetEndpoint("http")}/realms/fabric-pilot"))
    .WithEnvironment("KeycloakAdmin__BaseAddress", keycloak.GetEndpoint("http"))
    .WithEnvironment("KeycloakAdmin__Realm", "fabric-pilot")
    .WithEnvironment("KeycloakAdmin__ClientId", "fabric-pilot-user-admin")
    .WithEnvironment("KeycloakAdmin__ClientSecret", userAdminSecret)
    .WithEnvironment("KeycloakAdmin__StaffReaderClientId", "fabric-pilot-staff-reader")
    .WithEnvironment("KeycloakAdmin__StaffReaderClientSecret", staffReaderSecret)
    .WithReference(messaging)
    .WaitFor(messaging)
    .WithReference(blobs)
    .WaitFor(blobs)
    .WithEnvironment("AzureOpenAI__Endpoint", azureOpenAIEndpoint)
    .WithEnvironment("AzureOpenAI__Deployment", azureOpenAIDeployment)
    .WithEnvironment("AzureOpenAI__ApiKey", azureOpenAIApiKey)
    .WithEnvironment("AzureOpenAI__EmbeddingDeployment", azureOpenAIEmbeddingDeployment);

if (mailpit is not null)
{
    // The notifications module's e-mail lands in Mailpit too, unencrypted: Mailpit offers no TLS, and only this local
    // catcher is allowed none. A deployment gives the host its own SMTP server as the connection string mail
    // (smtp:// for STARTTLS, smtps:// for TLS), and its sender as Notifications:SenderAddress.
    var smtp = mailpit.GetEndpoint("smtp");
    host.WithEnvironment(
        "ConnectionStrings__mail",
        ReferenceExpression.Create($"smtp://{smtp.Property(EndpointProperty.Host)}:{smtp.Property(EndpointProperty.Port)}"))
        .WithEnvironment("Notifications__SenderAddress", "noreply@example.com")
        .WithEnvironment("Notifications__AllowUnencryptedSmtp", "true")
        .WaitFor(mailpit);
}
else
{
    // Mailpit takes mail without signing in, and so does a relay. A deployed SMTP server that requires authentication (Azure
    // Communication Services and most providers) gets the user name smtp-user-name and the secret smtp-password, both
    // given together or not at all (infra/README.md).
    var smtpUserName = builder.AddParameter("smtp-user-name");
    var smtpPassword = builder.AddParameter("smtp-password", secret: true);
    host.WithEnvironment("Notifications__SmtpUserName", smtpUserName)
        .WithEnvironment("Notifications__SmtpPassword", smtpPassword);
}

builder.AddViteApp("web", "../../web/app")
    .WithPnpm()
    // OIDC redirect URIs name this port; the dev server proxies /api to the host.
    .WithEndpoint("http", endpoint => endpoint.Port = 5173)
    .WithReference(host)
    .WaitFor(host)
    .WaitFor(keycloak)
    .WithEnvironment(
        "VITE_OIDC_AUTHORITY",
        ReferenceExpression.Create($"{keycloak.GetEndpoint("http")}/realms/fabric-pilot"));

builder.Build().Run();
