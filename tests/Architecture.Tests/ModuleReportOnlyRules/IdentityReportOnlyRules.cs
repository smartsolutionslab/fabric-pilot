namespace FabricPilot.Architecture.Tests.ModuleReportOnlyRules;

/// <summary>The Identity module's rules fabric ships report-only (its ADR-0021). fabric writes this file; never edit it.</summary>
public sealed class IdentityReportOnlyRules : IModuleReportOnlyRules
{
    public IReadOnlyList<(string Rule, string Release)> EnforcedFrom { get; } =
    [
        ("IdentityOnlyMappingsBuildDtos", "0.13.0"),
    ];
}
