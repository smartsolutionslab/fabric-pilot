using FabricPilot.BuildingBlocks.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FabricPilot.Rag.Tests;

/// <summary>Stands in for a module's DbContext: only its schema is used, to keep the crowded-index test apart. It is never created.</summary>
public sealed class SampleTenantShelfDbContext(
    DbContextOptions<SampleTenantShelfDbContext> options,
    ModuleDbContextDependencies dependencies)
    : ModuleDbContext(
        options,
        dependencies,
        Schema)
{
    public const string Schema = "rag_tests_tenant_shelf";
}
