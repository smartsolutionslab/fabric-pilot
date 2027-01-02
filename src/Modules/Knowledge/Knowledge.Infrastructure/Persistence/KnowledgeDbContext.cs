using FabricPilot.BuildingBlocks.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FabricPilot.Modules.Knowledge.Infrastructure.Persistence;

public sealed class KnowledgeDbContext(
    DbContextOptions<KnowledgeDbContext> options,
    ModuleDbContextDependencies dependencies)
    : ModuleDbContext(
        options,
        dependencies,
        Schema)
{
    /// <summary>The module's tables and its migrations history live in this schema.</summary>
    public const string Schema = "knowledge";
}
