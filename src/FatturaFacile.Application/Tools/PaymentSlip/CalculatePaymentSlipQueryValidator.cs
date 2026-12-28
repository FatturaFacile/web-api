// <copyright file="CalculatePaymentSlipQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Tools.PaymentSlip;

/// <summary>Validates <see cref="CalculatePaymentSlipQuery"/>.</summary>
public sealed class CalculatePaymentSlipQueryValidator : AbstractValidator<CalculatePaymentSlipQuery>
{
    /// <summary>Initializes a new instance of the <see cref="CalculatePaymentSlipQueryValidator"/> class.</summary>
    public CalculatePaymentSlipQueryValidator()
    {
        _ = RuleFor(q => q.Input).SetValidator(new PaymentSlipInputValidator()).OverridePropertyName("slip");
    }
}
