using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FabricPilot.Modules.Contracts.Infrastructure;

/// <summary>
/// The module's Infrastructure layer in the container: the conventions that read its assembly, then the module's own
/// services, which <c>AddOwnServices</c> registers in ContractsInfrastructureModule.Services.cs, a file the
/// project owns. Without that file the compiler drops the call (ADR-0023).
/// </summary>
public static partial class ContractsInfrastructureModule
{
    private static readonly Type Layer = typeof(ContractsInfrastructureModule);

    extension(IServiceCollection services)
    {
        public IServiceCollection AddContractsInfrastructure(IConfiguration configuration)
        {
            services
                .AddModuleDbContextOf(Layer, configuration)
                .AddModuleUnitOfWork(Layer)
                .AddModuleAdapters(Layer);
            AddOwnServices(services, configuration);
            return services;
        }
    }

    static partial void AddOwnServices(
        IServiceCollection services,
        IConfiguration configuration);
}
