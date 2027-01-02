using System.Reflection;

namespace FabricPilot.Architecture.Tests.Rules;

public sealed class HandlersReturnResults : IArchitectureRule
{
    public string Description => "Every handler in an Application assembly returns a Result.";

    public RuleScope Scope(ArchitectureModel model) => RuleScope.OfModules(model, "Application");

    public RuleProbe Probe => RuleProbe.Planting(
        "src/Modules/Planted/Planted.Application/PlantedHandler.cs",
        """
        using System.Threading.Tasks;

        namespace FabricPilot.Modules.Planted.Application;

        public sealed class PlantedHandler
        {
            public Task<string> HandleAsync() => Task.FromResult("planted");
        }
        """);

    public IEnumerable<string> Violations(ArchitectureModel model)
    {
        Ensure.That(model).IsNotNull();

        var handlers = model.ModuleAssemblies
            .Where(assembly => assembly.GetName().Name!.EndsWith(".Application", StringComparison.Ordinal))
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type => type is { IsClass: true, IsAbstract: false } && type.Name.EndsWith(
                "Handler",
                StringComparison.Ordinal));

        foreach (var handler in handlers)
        {
            foreach (var method in handler.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Where(method => method.Name.StartsWith("Handle", StringComparison.Ordinal)))
            {
                if (!IsResult(method.ReturnType))
                {
                    yield return $"{handler.FullName}.{method.Name} returns {method.ReturnType.Name}, not a Result.";
                }
            }
        }
    }

    private static bool IsResult(Type type)
    {
        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Task<>))
        {
            type = type.GetGenericArguments()[0];
        }

        return type.IsGenericType && type.GetGenericTypeDefinition().FullName == "FabricPilot.Kernel.Result`2";
    }
}
