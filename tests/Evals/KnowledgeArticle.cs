namespace FabricPilot.Evals;

/// <summary>A published article of the dataset's knowledge base, as the search would find it.</summary>
public sealed record KnowledgeArticle(
    string Title,
    string Body);
