// <copyright file="DecideSwapCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Validates <see cref="DecideSwapCommand"/>.</summary>
public sealed class DecideSwapCommandValidator : AbstractValidator<DecideSwapCommand>
{
    private const int MaxReason = 1000;

    /// <summary>Initializes a new instance of the <see cref="DecideSwapCommandValidator"/> class.</summary>
    public DecideSwapCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.Decision))
            {
                context.AddFailure("decision", "The decision field is required.");
            }
            else if (command.Decision is not (RespondToSwapCommandValidator.Approve or RespondToSwapCommandValidator.Reject))
            {
                context.AddFailure("decision", "The selected decision is invalid.");
            }
            else if (string.Equals(command.Decision, RespondToSwapCommandValidator.Reject, StringComparison.Ordinal) && string.IsNullOrWhiteSpace(command.RejectionReason))
            {
                context.AddFailure("rejection_reason", "The rejection reason field is required when decision is reject.");
            }

            if (command.RejectionReason is { Length: > MaxReason })
            {
                context.AddFailure("rejection_reason", "The rejection reason field must not be greater than 1000 characters.");
            }
        });
    }
}
