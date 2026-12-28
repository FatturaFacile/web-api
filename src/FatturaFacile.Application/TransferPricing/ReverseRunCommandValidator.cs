// <copyright file="ReverseRunCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Validates a reversal.</summary>
public sealed class ReverseRunCommandValidator : AbstractValidator<ReverseRunCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReverseRunCommandValidator"/> class.</summary>
    public ReverseRunCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
    {
        TransferPricingChecks.Required(context, "reason", new Optional<string?>(command.Reason), 1000, creating: true);
        if (!string.IsNullOrWhiteSpace(command.Reason) && command.Reason.Trim().Length < 3)
        {
            context.AddFailure("reason", "The reason field must be at least 3 characters.");
        }
    });
    }
}
