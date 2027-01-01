using System.Reflection;
using FabricPilot.BuildingBlocks.Agents;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace FabricPilot.Architecture.Tests.Rules;

/// <summary>
/// An agent's tool requires of its caller what the endpoints that send its request require, so every request a module
/// makes a tool of with <see cref="DispatcherTool"/><c>.For&lt;TRequest&gt;</c> needs an endpoint marked
/// <c>.Sends&lt;TRequest&gt;()</c>: without one the tool is refused at every call. It reads the host's own endpoint table
/// once in Development and once in Production, and counts an endpoint mapped in either.
/// </summary>
public sealed class EveryAgentToolRequestHasAnEndpoint : IArchitectureRule
{
    public string Description => "Every command or query a module makes an agent's tool of is sent by an endpoint marked .Sends<TRequest>(), whose authorization the tool then requires.";

    public RuleScope Scope(ArchitectureModel model) => RuleScope.OfModules(model);

    public RuleProbe Probe => RuleProbe.Planting(
        "src/Modules/Planted/Planted.Application/PlantedAgent.cs",
        """
        using FabricPilot.BuildingBlocks.Agents;
        using FabricPilot.BuildingBlocks.Messaging;
        using Microsoft.Extensions.AI;

        namespace FabricPilot.Modules.Planted.Application;

        public static class PlantedAgent
        {
            public static AITool Tool(IDispatcher dispatcher) => DispatcherTool.For<PlantedQuery>(dispatcher, "planted");
        }
        """).With(
        "src/Modules/Planted/Planted.Application/PlantedQuery.cs",
        """
        using FabricPilot.BuildingBlocks.Messaging;

        namespace FabricPilot.Modules.Planted.Application;

        public sealed record PlantedQuery : IQuery<string>;
        """);

    public IEnumerable<string> Violations(ArchitectureModel model)
    {
        Ensure.That(model).IsNotNull();

        var requests = model.ModuleAssemblies
            .SelectMany(assembly => assembly.GetTypes())
            .SelectMany(type => type.GetMethods(EveryAgentToolRequestIsValid.Declared).Cast<MethodBase>().Concat(type.GetConstructors(EveryAgentToolRequestIsValid.Declared)))
            .SelectMany(EveryAgentToolRequestIsValid.ToolRequests)
            .ToHashSet();
        if (requests.Count == 0) return [];

        var sent = Sent(model, Environments.Development).Concat(Sent(model, Environments.Production)).ToHashSet();
        return [.. requests
            .Where(request => !sent.Contains(request))
            .Select(request => $"{request.FullName} is an agent's tool, but no endpoint sends it: mark the endpoint that sends it with .Sends<{request.Name}>(), whose authorization the tool then requires of its caller.")
            .Order(StringComparer.Ordinal)];
    }

    private static List<Type> Sent(
        ArchitectureModel model,
        string environment)
    {
        var services = model.HostsOf([typeof(Program)], environment).Single();
        return [.. services.GetRequiredService<EndpointDataSource>().Endpoints
            .SelectMany(endpoint => endpoint.Metadata.GetOrderedMetadata<SendsRequest>())
            .Select(sends => sends.Request)];
    }
}
