using Application.Abstractions.Messaging;
using FluentValidation;
using FluentValidation.Results;
using SharedKernel;

namespace Application.Abstractions.Behaviors;

/// <summary>
/// Provides static helper classes for decorating command handlers with validation logic, ensuring that commands are
/// validated before being processed by the underlying handler.
/// </summary>
/// <remarks>The ValidationDecorator class contains nested handler implementations that wrap existing command
/// handlers and apply one or more validators to incoming commands. If validation fails, the handler returns a failure
/// result containing the validation errors; otherwise, it delegates processing to the inner handler. This approach
/// enables separation of validation concerns from command handling logic and promotes consistent validation across
/// command handlers.</remarks>
internal static class ValidationDecorator
{
    /// <summary>
    /// Handles commands by validating them and delegating to an inner command handler.
    /// </summary>
    /// <remarks>This class ensures that commands are validated before they are handled. If validation fails,
    /// it returns a failure result containing the validation errors.</remarks>
    /// <typeparam name="TCommand">The type of command that this handler processes, which must implement the ICommand interface.</typeparam>
    /// <typeparam name="TResponse">The type of response that the command handler returns, associated with the command type.</typeparam>
    /// <param name="innerHandler">The inner command handler that processes the command if validation succeeds.</param>
    /// <param name="validators">A collection of validators that are used to validate the command before processing.</param>
    internal sealed class CommandHandler<TCommand, TResponse>(
        ICommandHandler<TCommand, TResponse> innerHandler,
        IEnumerable<IValidator<TCommand>> validators)
        : ICommandHandler<TCommand, TResponse>
        where TCommand : ICommand<TResponse>
    {
        public async Task<Result<TResponse>> Handle(TCommand command, CancellationToken cancellationToken)
        {
            ValidationFailure[] validationFailures = await ValidateAsync(command, validators);

            if (validationFailures.Length == 0)
            {
                return await innerHandler.Handle(command, cancellationToken);
            }

            return Result.Failure<TResponse>(CreateValidationError(validationFailures));
        }
    }

    /// <summary>
    /// Handles commands by validating them and delegating to an inner command handler if validation succeeds.
    /// </summary>
    /// <remarks>This handler ensures that commands are validated before they are executed, returning
    /// validation errors if any are found.</remarks>
    /// <typeparam name="TCommand">Specifies the type of command that this handler processes, which must implement the ICommand interface.</typeparam>
    /// <param name="innerHandler">The inner command handler that processes the command if validation passes.</param>
    /// <param name="validators">A collection of validators that are used to validate the command before processing.</param>
    internal sealed class CommandBaseHandler<TCommand>(
        ICommandHandler<TCommand> innerHandler,
        IEnumerable<IValidator<TCommand>> validators)
        : ICommandHandler<TCommand>
        where TCommand : ICommand
    {
        public async Task<Result> Handle(TCommand command, CancellationToken cancellationToken)
        {
            ValidationFailure[] validationFailures = await ValidateAsync(command, validators);

            if (validationFailures.Length == 0)
            {
                return await innerHandler.Handle(command, cancellationToken);
            }

            return Result.Failure(CreateValidationError(validationFailures));
        }
    }

    private static async Task<ValidationFailure[]> ValidateAsync<TCommand>(
        TCommand command,
        IEnumerable<IValidator<TCommand>> validators)
    {
        if (!validators.Any())
        {
            return [];
        }

        var context = new ValidationContext<TCommand>(command);

        ValidationResult[] validationResults = await Task.WhenAll(
            validators.Select(validator => validator.ValidateAsync(context)));

        ValidationFailure[] validationFailures = validationResults
            .Where(validationResult => !validationResult.IsValid)
            .SelectMany(validationResult => validationResult.Errors)
            .ToArray();

        return validationFailures;
    }

    private static ValidationError CreateValidationError(ValidationFailure[] validationFailures) =>
        new(validationFailures.Select(f => Error.Problem(f.ErrorCode, f.ErrorMessage)).ToArray());
}
