// <copyright file="PreviewSelfBillingRunQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>Validates <see cref="PreviewSelfBillingRunQuery"/>.</summary>
public sealed class PreviewSelfBillingRunQueryValidator : AbstractValidator<PreviewSelfBillingRunQuery>
{
    /// <summary>Initializes a new instance of the <see cref="PreviewSelfBillingRunQueryValidator"/> class.</summary>
    public PreviewSelfBillingRunQueryValidator()
    {
        _ = RuleFor(q => q.Input).NotNull().SetValidator(new SelfBillingRunInputValidator());
    }
}
