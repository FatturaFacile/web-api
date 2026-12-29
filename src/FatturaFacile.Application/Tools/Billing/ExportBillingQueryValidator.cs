// <copyright file="ExportBillingQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>Validates <see cref="ExportBillingQuery"/>.</summary>
public sealed class ExportBillingQueryValidator : AbstractValidator<ExportBillingQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ExportBillingQueryValidator"/> class.</summary>
    public ExportBillingQueryValidator()
    {
        _ = RuleFor(q => q.Tool).Must(BillingTools.IsKnown).OverridePropertyName("tool");
        _ = RuleFor(q => q.Input).SetValidator(new BillingInputValidator()).OverridePropertyName("document");
    }
}
