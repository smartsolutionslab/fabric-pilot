using FabricPilot.BuildingBlocks.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FabricPilot.Modules.Contracts.Infrastructure.Persistence;

public sealed class ContractsDbContext(
    DbContextOptions<ContractsDbContext> options,
    ModuleDbContextDependencies dependencies)
    : ModuleDbContext(
        options,
        dependencies,
        Schema)
{
    /// <summary>The module's tables and its migrations history live in this schema.</summary>
    public const string Schema = "contracts";
}
