// <copyright file="TaxSupplyValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MultiCountryTaxEngine;
using FluentValidation;

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>The rules shared by every request that describes a supply.</summary>
/// <typeparam name="T">The request.</typeparam>
public abstract class TaxSupplyValidator<T> : AbstractValidator<T>
    where T : TaxSupplyCommand
{
    /// <summary>Initializes a new instance of the <see cref="TaxSupplyValidator{T}"/> class.</summary>
    protected TaxSupplyValidator()
    {
        _ = RuleFor(c => c.SellerCountry).NotEmpty().Matches("^[A-Za-z]{2}$");
        _ = RuleFor(c => c.BuyerCountry).NotEmpty().Matches("^[A-Za-z]{2}$");
        _ = RuleFor(c => c.BuyerType).NotEmpty().Must(v => MultiCountryBuyerTypes.All.Contains(v, StringComparer.Ordinal)).WithMessage("The selected buyer type is invalid.");
        _ = RuleFor(c => c.ProductCategory).NotEmpty().Must(v => MultiCountryProductCategories.All.Contains(v, StringComparer.Ordinal)).WithMessage("The selected product category is invalid.");
        _ = RuleFor(c => c.SupplyDate).NotNull();
        _ = RuleFor(c => c.NetAmount).NotNull().InclusiveBetween(0m, 999_999_999_999m);
        _ = RuleFor(c => c.RateType).MaximumLength(30);
        _ = RuleFor(c => c.BuyerVatNumber).MaximumLength(40);
        _ = RuleFor(c => c.EuDistanceSalesYtdEur).GreaterThanOrEqualTo(0m);
        _ = RuleFor(c => c.ChMailOrderSalesYtdChf).GreaterThanOrEqualTo(0m);
        _ = RuleFor(c => c.InvoiceNumber).MaximumLength(60).Matches(@"^[^\p{C}]*$");
        _ = RuleFor(c => c.CurrencyCode).Matches("^[A-Za-z]{3}$").When(c => !string.IsNullOrEmpty(c.CurrencyCode));
    }
}
