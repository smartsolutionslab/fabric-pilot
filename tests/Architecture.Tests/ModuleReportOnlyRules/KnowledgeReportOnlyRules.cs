namespace FabricPilot.Architecture.Tests.ModuleReportOnlyRules;

/// <summary>The Knowledge module's rules fabric ships report-only (its ADR-0021). fabric writes this file; never edit it.</summary>
public sealed class KnowledgeReportOnlyRules : IModuleReportOnlyRules
{
    public IReadOnlyList<(string Rule, string Release)> EnforcedFrom { get; } =
    [
        ("KnowledgeOnlyMappingsBuildDtos", "0.13.0"),
    ];
}
