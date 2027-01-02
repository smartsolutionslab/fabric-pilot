namespace FabricPilot.Architecture.Tests.ModuleReportOnlyRules;

/// <summary>The Documents module's rules fabric ships report-only (its ADR-0021). fabric writes this file; never edit it.</summary>
public sealed class DocumentsReportOnlyRules : IModuleReportOnlyRules
{
    public IReadOnlyList<(string Rule, string Release)> EnforcedFrom { get; } =
    [
        ("DocumentsOnlyMappingsBuildDtos", "0.13.0"),
    ];
}
