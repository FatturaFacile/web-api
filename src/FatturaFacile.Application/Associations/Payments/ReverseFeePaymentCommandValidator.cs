// <copyright file="ReverseFeePaymentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Payments;

/// <summary>Validates <see cref="ReverseFeePaymentCommand"/>.</summary>
public sealed class ReverseFeePaymentCommandValidator : AbstractValidator<ReverseFeePaymentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReverseFeePaymentCommandValidator"/> class.</summary>
    /// <param name="timeProvider">The time provider.</param>
    public ReverseFeePaymentCommandValidator(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);
        _ = RuleFor(x => x.Reason).NotEmpty().MaximumLength(255).OverridePropertyName("reason");
        _ = RuleFor(x => x.ReversedOn)
            .Must(day => day <= DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime))
            .When(x => x.ReversedOn is not null)
            .OverridePropertyName("reversed_on");
    }
}
