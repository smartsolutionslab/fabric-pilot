using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace FabricPilot.BuildingBlocks.Modules;

public static class ModuleEndpoints
{
    extension(RouteGroupBuilder group)
    {
        /// <summary>Maps one module's endpoints into the route group the module was given.</summary>
        public RouteGroupBuilder MapModuleEndpoints<TModule>()
            where TModule : IModule
        {
            Ensure.That(group).IsNotNull();

            group.WithMetadata(new MappedByModule(typeof(TModule).Assembly));
            group.RequireAuthorization().RequireAPerson();
            group.MapEndpointsIn(typeof(TModule).Assembly);
            return group;
        }
    }
}
