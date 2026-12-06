// <copyright file="CancelPaymentRunCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Validates the cancellation of a payment run: the reason is optional (up to 1000 characters).
/// </summary>
public sealed class CancelPaymentRunCommandValidator : AbstractValidator<CancelPaymentRunCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CancelPaymentRunCommandValidator"/> class.
    /// </summary>
    public CancelPaymentRunCommandValidator()
    {
        _ = RuleFor(c => c.Reason.Value)
            .MaximumLength(PayableRuleLimits.ReasonMaxLength)
            .WithMessage("The reason field must not be greater than 1000 characters.")
            .OverridePropertyName("reason");
    }
}
