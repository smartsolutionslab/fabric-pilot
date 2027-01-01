using Microsoft.AspNetCore.Http.HttpResults;

namespace Microsoft.AspNetCore.Http;

public static class ResultHttpExtensions
{
    extension<TValue, TError>(Result<TValue, TError> result)
        where TValue : notnull
        where TError : ApiError
    {
        /// <summary>200 with the value, or problem details carrying the error's status and code.</summary>
        /// <remarks>The typed union tells the OpenAPI document what a success returns, so clients are generated with its type.</remarks>
        public Results<Ok<TValue>, ProblemHttpResult> ToHttpResult() =>
            result.Match<Results<Ok<TValue>, ProblemHttpResult>>(
                value => TypedResults.Ok(value),
                error => TypedResults.Problem(
                    title: error.Message,
                    statusCode: (int)error.Status,
                    extensions: new Dictionary<string, object?> { ["code"] = error.Code }));

        /// <summary>200 with what <paramref name="answer"/> makes of the value, or problem details carrying the error's status and code: a value object answers its raw value, which the OpenAPI document describes.</summary>
        public Results<Ok<TAnswer>, ProblemHttpResult> ToHttpResult<TAnswer>(Func<TValue, TAnswer> answer)
        {
            Ensure.That(answer).IsNotNull();

            return result.Match<Results<Ok<TAnswer>, ProblemHttpResult>>(
                value => TypedResults.Ok(answer(value)),
                error => TypedResults.Problem(
                    title: error.Message,
                    statusCode: (int)error.Status,
                    extensions: new Dictionary<string, object?> { ["code"] = error.Code }));
        }

        /// <summary>201 with the value and its location, or problem details carrying the error's status and code: for a create.</summary>
        public Results<Created<TValue>, ProblemHttpResult> ToCreatedHttpResult(Func<TValue, string> location)
        {
            Ensure.That(location).IsNotNull();

            return result.Match<Results<Created<TValue>, ProblemHttpResult>>(
                value => TypedResults.Created(location(value), value),
                error => TypedResults.Problem(
                    title: error.Message,
                    statusCode: (int)error.Status,
                    extensions: new Dictionary<string, object?> { ["code"] = error.Code }));
        }

        /// <summary>201 with what <paramref name="answer"/> makes of the value and its location, or problem details carrying the error's status and code: for a create that answers a value object.</summary>
        public Results<Created<TAnswer>, ProblemHttpResult> ToCreatedHttpResult<TAnswer>(
            Func<TValue, TAnswer> answer,
            Func<TAnswer, string> location)
        {
            Ensure.That(answer).IsNotNull();
            Ensure.That(location).IsNotNull();

            return result.Match<Results<Created<TAnswer>, ProblemHttpResult>>(
                value => CreatedAt(location, answer(value)),
                error => TypedResults.Problem(
                    title: error.Message,
                    statusCode: (int)error.Status,
                    extensions: new Dictionary<string, object?> { ["code"] = error.Code }));
        }
    }

    private static Created<TAnswer> CreatedAt<TAnswer>(
        Func<TAnswer, string> location,
        TAnswer answer) => TypedResults.Created(location(answer), answer);
}
