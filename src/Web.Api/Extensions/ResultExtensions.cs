using SharedKernel;

namespace Web.Api.Extensions;

public static class ResultExtensions
{
    /// <summary>
    /// Executes the specified function based on whether the result represents a success or a failure, and returns the
    /// corresponding value.
    /// </summary>
    /// <remarks>This method enables functional-style handling of success and failure cases, allowing callers
    /// to provide separate logic for each outcome.</remarks>
    /// <typeparam name="TOut">The type of the value returned by the success or failure function.</typeparam>
    /// <param name="result">The result to evaluate for success or failure.</param>
    /// <param name="onSuccess">A function to invoke if the result is successful. The function returns a value of type TOut.</param>
    /// <param name="onFailure">A function to invoke if the result is a failure. The function receives the result as a parameter and returns a
    /// value of type TOut.</param>
    /// <returns>The value returned by the onSuccess function if the result is successful; otherwise, the value returned by the
    /// onFailure function.</returns>
    public static TOut Match<TOut>(
        this Result result,
        Func<TOut> onSuccess,
        Func<Result, TOut> onFailure)
    {
        return result.IsSuccess ? onSuccess() : onFailure(result);
    }

    /// <summary>
    /// Evaluates the specified result and executes the corresponding function based on whether the operation succeeded
    /// or failed.
    /// </summary>
    /// <remarks>Use this method to handle both success and failure cases in a single expression, enabling
    /// functional-style result processing.</remarks>
    /// <typeparam name="TIn">The type of the value contained in the result.</typeparam>
    /// <typeparam name="TOut">The type of the value returned by the success or failure function.</typeparam>
    /// <param name="result">The result of an operation to evaluate.</param>
    /// <param name="onSuccess">A function to execute if the result is successful. Receives the value of type TIn and returns a value of type
    /// TOut.</param>
    /// <param name="onFailure">A function to execute if the result is a failure. Receives the failed result and returns a value of type TOut.</param>
    /// <returns>The value returned by the onSuccess function if the result is successful; otherwise, the value returned by the
    /// onFailure function.</returns>
    public static TOut Match<TIn, TOut>(
        this Result<TIn> result,
        Func<TIn, TOut> onSuccess,
        Func<Result<TIn>, TOut> onFailure)
    {
        return result.IsSuccess ? onSuccess(result.Value) : onFailure(result);
    }
}
