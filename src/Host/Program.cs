using FabricPilot.BuildingBlocks.Modules;

var builder = WebApplication.CreateBuilder(args);
builder.AddServiceDefaults();

var modules = ModuleDiscovery.Discover(AppContext.BaseDirectory);
foreach (var module in modules)
{
    module.AddServices(builder.Services, builder.Configuration);
}

builder.Services.AddOpenApi(options => options.DescribeAsOpenApi31().DescribeValueObjects().DescribePaging());
builder.Services.AddKeycloakAuthentication(builder.Configuration, builder.Environment);
builder.Services.AddKeycloakRoles();
builder.Services.AddUniqueConstraintResponses();
builder.Services.AddConcurrencyConflictResponses();
builder.Services.AddErrorResponses();
builder.Services.AddAzureOpenAIChatClient(builder.Configuration);
builder.Services.AddAzureOpenAIEmbeddingGenerator(builder.Configuration);
builder.Services.AddModuleVectorIndexes(builder.Configuration);
builder.Services.AddDispatcher();
builder.Services.AddTenancy();
builder.Services.AddTenantDirectory();
builder.Services.AddMessaging(builder.Configuration, modules);
// An agent's tool reads the HTTP request it runs in, to check its caller against the endpoints that send its request.
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

app.UseExceptionHandler();
app.UseBadRequestResponses();
app.UseAuthentication();
app.UseAuthorization();
if (app.Environment.IsDevelopment())
{
    // The frontend's client is generated from the document without signing in.
    app.MapOpenApi().AllowAnonymous();
}

app.MapDefaultEndpoints();
app.MapGet(
    "/me",
    (System.Security.Claims.ClaimsPrincipal user) => TypedResults.Ok(new FabricPilot.Host.CurrentUser(user.FindFirst("preferred_username")?.Value)))
    .RequireAuthorization();
app.MapGet(
    "/me/tenant",
    (FabricPilot.BuildingBlocks.Tenancy.ITenantContext tenant) => TypedResults.Ok(new FabricPilot.Host.CurrentTenant(tenant.TenantId)))
    .RequireAuthorization();
app.MapGet(
    "/tenants",
    (Page? page, PageSize? pageSize, FabricPilot.BuildingBlocks.Tenancy.ITenantDirectory directory) => TypedResults.Ok(directory.List(
        page ?? Page.First,
        pageSize ?? PageSize.Default)))
    .RequireAuthorization()
    .RequireAuthorization(FabricPilot.BuildingBlocks.Tenancy.TenantDirectoryPolicies.ListTenants);
foreach (var module in modules)
{
    module.MapEndpoints(app);
}

// Wolverine's command line writes the handler code this host runs outside development (.github/scripts/codegen.sh).
if (args is ["codegen", ..]) return await JasperFx.CommandLineHostingExtensions.RunJasperFxCommands(app, args);

app.Run();
return 0;

