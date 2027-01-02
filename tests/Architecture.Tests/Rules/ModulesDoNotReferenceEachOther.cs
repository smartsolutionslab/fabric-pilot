namespace FabricPilot.Architecture.Tests.Rules;

public sealed class ModulesDoNotReferenceEachOther : IArchitectureRule
{
    private const string ModulePrefix = "FabricPilot.Modules.";

    public string Description => "No module references another module's assemblies.";

    public RuleScope Scope(ArchitectureModel model) => RuleScope.OfModules(model);

    public RuleProbe Probe => RuleProbe
        .Planting(
            "src/Modules/Planted/Planted.Domain/PlantedRecord.cs",
            """
            using FabricPilot.Modules.Other.Domain;

            namespace FabricPilot.Modules.Planted.Domain;

            public sealed record PlantedRecord(OtherRecord Other);
            """)
        .With(
            "src/Modules/Other/Other.Domain/OtherRecord.cs",
            "namespace FabricPilot.Modules.Other.Domain; public sealed record OtherRecord;");

    public IEnumerable<string> Violations(ArchitectureModel model)
    {
        Ensure.That(model).IsNotNull();

        foreach (var assembly in model.ModuleAssemblies)
        {
            var name = assembly.GetName().Name!;
            var module = ModuleOf(name);
            foreach (var reference in assembly.GetReferencedAssemblies().Select(reference => reference.Name!))
            {
                if (reference.StartsWith(ModulePrefix, StringComparison.Ordinal) && ModuleOf(reference) != module)
                {
                    yield return $"{name} references {reference}.";
                }
            }
        }
    }

    private static string ModuleOf(string assemblyName) => assemblyName[ModulePrefix.Length..].Split('.')[0];
}
