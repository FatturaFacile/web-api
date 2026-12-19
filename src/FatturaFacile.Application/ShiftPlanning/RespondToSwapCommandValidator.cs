// <copyright file="RespondToSwapCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Validates <see cref="RespondToSwapCommand"/>.</summary>
public sealed class RespondToSwapCommandValidator : AbstractValidator<RespondToSwapCommand>
{
    /// <summary>The answer that accepts the swap.</summary>
    public const string Approve = "approve";

    /// <summary>The answer that declines the swap.</summary>
    public const string Reject = "reject";

    /// <summary>Initializes a new instance of the <see cref="RespondToSwapCommandValidator"/> class.</summary>
    public RespondToSwapCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.Decision))
            {
                context.AddFailure("decision", "The decision field is required.");
            }
            else if (command.Decision is not (Approve or Reject))
            {
                context.AddFailure("decision", "The selected decision is invalid.");
            }
        });
    }
}
