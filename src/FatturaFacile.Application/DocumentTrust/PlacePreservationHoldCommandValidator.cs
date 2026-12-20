// <copyright file="PlacePreservationHoldCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Validates <see cref="PlacePreservationHoldCommand"/>.</summary>
public sealed class PlacePreservationHoldCommandValidator : AbstractValidator<PlacePreservationHoldCommand>
{
    /// <summary>The longest reason.</summary>
    public const int MaxReasonLength = 500;

    /// <summary>Initializes a new instance of the <see cref="PlacePreservationHoldCommandValidator"/> class.</summary>
    public PlacePreservationHoldCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.Reason))
            {
                context.AddFailure("reason", "The reason field is required.");
            }
            else if (command.Reason.Length > MaxReasonLength)
            {
                context.AddFailure("reason", $"The reason field must not be greater than {MaxReasonLength} characters.");
            }
        });
    }
}
