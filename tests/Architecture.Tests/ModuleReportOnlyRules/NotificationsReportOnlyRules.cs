namespace FabricPilot.Architecture.Tests.ModuleReportOnlyRules;

/// <summary>The Notifications module's rules fabric ships report-only (its ADR-0021). fabric writes this file; never edit it.</summary>
public sealed class NotificationsReportOnlyRules : IModuleReportOnlyRules
{
    public IReadOnlyList<(string Rule, string Release)> EnforcedFrom { get; } =
    [
        ("NotificationsOnlyMappingsBuildDtos", "0.13.0"),
    ];
}
