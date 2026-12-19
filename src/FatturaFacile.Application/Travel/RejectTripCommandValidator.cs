// <copyright file="RejectTripCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Travel;

/// <summary>Validates <see cref="RejectTripCommand"/>.</summary>
public sealed class RejectTripCommandValidator : AbstractValidator<RejectTripCommand>
{
    private const int MaxReason = 2000;

    /// <summary>Initializes a new instance of the <see cref="RejectTripCommandValidator"/> class.</summary>
    public RejectTripCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.Reason))
            {
                context.AddFailure("reason", "The reason field is required.");
            }
            else if (command.Reason.Length > MaxReason)
            {
                context.AddFailure("reason", "The reason field must not be greater than 2000 characters.");
            }
        });
    }
}
