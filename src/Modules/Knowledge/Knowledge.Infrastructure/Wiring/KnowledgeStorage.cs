using FabricPilot.Modules.Knowledge.Application;
using FabricPilot.Modules.Knowledge.Infrastructure;
using Microsoft.Extensions.Configuration;

namespace Microsoft.Extensions.DependencyInjection;

public static class KnowledgeStorage
{
    extension(IServiceCollection services)
    {
        /// <summary>
        /// The articles' chunks in the shared vector index the host registers for every module, and a lock per article on a
        /// connection pool of the locks' own.
        /// </summary>
        public IServiceCollection AddKnowledgeStorage(IConfiguration configuration)
        {
            Ensure.That(configuration).IsNotNull();

            return services
                .AddScoped<IArticleIndex, SharedArticleIndex>()
                .AddSingleton(_ => new ArticleLockConnections(configuration))
                .AddScoped<IArticleLocks, ArticleLocks>();
        }
    }
}
