using Microsoft.AspNetCore.Http.HttpResults;

namespace Microsoft.AspNetCore.Http;

/// <summary>
/// The project's own answers of a result, beside the generated <see cref="ResultHttpExtensions"/>: a success that is
/// neither <c>200</c> with a value nor <c>201</c> with a location, such as a file or <c>204</c>.
/// </summary>
public static class ResultHttpAnswers
{
    extension<TValue, TError>(Result<TValue, TError> result)
        where TValue : notnull
        where TError : ApiError
    {
        /// <summary>
        /// The success as <paramref name="onSuccess"/> makes it, or problem details carrying the error's status and
        /// code. Not named <c>ToHttpResult</c>: the generated method of that name answers <c>200</c> with what its
        /// function returns, so it would write the answer itself as JSON.
        /// </summary>
        public Results<TSuccess, ProblemHttpResult> ToHttpAnswer<TSuccess>(Func<TValue, TSuccess> onSuccess)
            where TSuccess : IResult
        {
            Ensure.That(onSuccess).IsNotNull();

            return result.Match<Results<TSuccess, ProblemHttpResult>>(
                value => onSuccess(value),
                error => TypedResults.Problem(
                    title: error.Message,
                    statusCode: (int)error.Status,
                    extensions: new Dictionary<string, object?> { ["code"] = error.Code }));
        }
    }
}
