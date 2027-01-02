using FabricPilot.Modules.Knowledge.Application.Queries.SuggestAnswer;

namespace FabricPilot.Modules.Knowledge.Application.DTOs;

public static class SuggestedAnswerMappings
{
    extension(SuggestedAnswer suggestion)
    {
        public SuggestedAnswerDto ToDto()
        {
            Ensure.That(suggestion).IsNotNull();
            return new SuggestedAnswerDto(
                suggestion.Drafted,
                suggestion.Text,
                [.. suggestion.Sources.Select(source => new SuggestionSourceDto(source.Article.Value, source.Title))]);
        }
    }
}
