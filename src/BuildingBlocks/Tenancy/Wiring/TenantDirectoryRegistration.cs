using FabricPilot.BuildingBlocks.Tenancy;
using Microsoft.AspNetCore.Authorization;

namespace Microsoft.Extensions.DependencyInjection;

public static class TenantDirectoryRegistration
{
    extension(IServiceCollection services)
    {
        /// <summary>The tenants staff may write for (<see cref="ConfiguredTenants"/>) and the policy of the host's list of them.</summary>
        public IServiceCollection AddTenantDirectory()
        {
            Ensure.That(services).IsNotNull();

            new TenantDirectoryPolicies().AddPolicies(new AuthorizationBuilder(services.AddAuthorizationCore()));
            return services.AddSingleton<ITenantDirectory, ConfiguredTenants>();
        }
    }
}
