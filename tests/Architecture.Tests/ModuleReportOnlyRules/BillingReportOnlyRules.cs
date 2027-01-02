namespace FabricPilot.Architecture.Tests.ModuleReportOnlyRules;

/// <summary>The Billing module's rules fabric ships report-only (its ADR-0021). fabric writes this file; never edit it.</summary>
public sealed class BillingReportOnlyRules : IModuleReportOnlyRules
{
    public IReadOnlyList<(string Rule, string Release)> EnforcedFrom { get; } =
    [
        ("BillingOnlyMappingsBuildDtos", "0.13.0"),
    ];
}
