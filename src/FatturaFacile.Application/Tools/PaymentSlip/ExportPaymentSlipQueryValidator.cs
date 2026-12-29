// <copyright file="ExportPaymentSlipQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Tools.PaymentSlip;

/// <summary>Validates <see cref="ExportPaymentSlipQuery"/>.</summary>
public sealed class ExportPaymentSlipQueryValidator : AbstractValidator<ExportPaymentSlipQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ExportPaymentSlipQueryValidator"/> class.</summary>
    public ExportPaymentSlipQueryValidator()
    {
        _ = RuleFor(q => q.Input).SetValidator(new PaymentSlipInputValidator()).OverridePropertyName("slip");
    }
}
