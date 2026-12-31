// <copyright file="ListTaxPaymentCodesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Validates <see cref="ListTaxPaymentCodesQuery"/>.</summary>
public sealed class ListTaxPaymentCodesQueryValidator : AbstractValidator<ListTaxPaymentCodesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListTaxPaymentCodesQueryValidator"/> class.</summary>
    public ListTaxPaymentCodesQueryValidator()
    {
        _ = RuleFor(q => q.Search).MaximumLength(40).OverridePropertyName("search");
        _ = RuleFor(q => q.Section).MaximumLength(20).OverridePropertyName("section");
        _ = RuleFor(q => q.Group).MaximumLength(20).OverridePropertyName("group");
    }
}
