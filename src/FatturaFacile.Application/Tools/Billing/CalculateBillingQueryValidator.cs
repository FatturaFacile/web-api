// <copyright file="CalculateBillingQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>Validates <see cref="CalculateBillingQuery"/>.</summary>
public sealed class CalculateBillingQueryValidator : AbstractValidator<CalculateBillingQuery>
{
    /// <summary>Initializes a new instance of the <see cref="CalculateBillingQueryValidator"/> class.</summary>
    public CalculateBillingQueryValidator()
    {
        _ = RuleFor(q => q.Tool).Must(BillingTools.IsKnown).OverridePropertyName("tool");
        _ = RuleFor(q => q.Input).SetValidator(new BillingInputValidator()).OverridePropertyName("document");
    }
}
