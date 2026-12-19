// <copyright file="DeclinePublicSigningCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Validates <see cref="DeclinePublicSigningCommand"/>.</summary>
public sealed class DeclinePublicSigningCommandValidator : AbstractValidator<DeclinePublicSigningCommand>
{
    private const int MinReason = 3;
    private const int MaxReason = 1000;

    /// <summary>Initializes a new instance of the <see cref="DeclinePublicSigningCommandValidator"/> class.</summary>
    public DeclinePublicSigningCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.Reason))
            {
                context.AddFailure("reason", "The reason field is required.");
            }
            else if (command.Reason.Length < MinReason)
            {
                context.AddFailure("reason", "The reason field must be at least 3 characters.");
            }
            else if (command.Reason.Length > MaxReason)
            {
                context.AddFailure("reason", "The reason field must not be greater than 1000 characters.");
            }
        });
    }
}
