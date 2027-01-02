using System.Reflection;

namespace FabricPilot.Architecture.Tests.Rules;

public sealed class AggregatesHaveNoPublicSetters : IArchitectureRule
{
    public string Description => "No aggregate root exposes a public setter.";

    public RuleScope Scope(ArchitectureModel model) => RuleScope.OfModules(model);

    /// <summary>It plants the base too: a project of event-sourced modules alone does not have it.</summary>
    public RuleProbe Probe => RuleProbe.Planting(
        "src/Modules/Planted/Planted.Domain/PlantedOrder.cs",
        """
        using FabricPilot.BuildingBlocks.Domain;

        namespace FabricPilot.Modules.Planted.Domain;

        public sealed class PlantedOrder : AggregateRoot<int>
        {
            public int Size { get; set; }
        }
        """).With(
        "src/FabricPilot.BuildingBlocks.Domain/AggregateRoot.cs",
        """
        namespace FabricPilot.BuildingBlocks.Domain;

        public abstract class AggregateRoot<TIdentifier>;
        """);

    public IEnumerable<string> Violations(ArchitectureModel model)
    {
        Ensure.That(model).IsNotNull();

        return model.ModuleAssemblies
            .SelectMany(assembly => assembly.GetTypes())
            .Where(IsAggregateRoot)
            .SelectMany(type => type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(property => property.SetMethod is { IsPublic: true })
                .Select(property => $"{type.FullName}.{property.Name} has a public setter."));
    }

    private static bool IsAggregateRoot(Type type)
    {
        for (var current = type.BaseType; current is not null; current = current.BaseType)
        {
            if (current.IsGenericType && current.GetGenericTypeDefinition().FullName == "FabricPilot.BuildingBlocks.Domain.AggregateRoot`1")
            {
                return true;
            }
        }

        return false;
    }
}
