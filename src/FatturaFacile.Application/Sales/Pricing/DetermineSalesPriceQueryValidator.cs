// <copyright file="DetermineSalesPriceQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Pricing;

/// <summary>
/// Validates <see cref="DetermineSalesPriceQuery"/> with the rules of Laravel "SalesPriceRequest".
/// </summary>
public sealed class DetermineSalesPriceQueryValidator : AbstractValidator<DetermineSalesPriceQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DetermineSalesPriceQueryValidator"/> class.
    /// </summary>
    /// <param name="products">The product lookup.</param>
    /// <param name="contacts">The contact lookup.</param>
    /// <param name="priceLists">The price list repository.</param>
    /// <param name="policies">The discount policy repository.</param>
    public DetermineSalesPriceQueryValidator(
        IProductLookup products,
        IContactPricingLookup contacts,
        IRepository<PriceList> priceLists,
        IRepository<DiscountPolicy> policies)
    {
        ArgumentNullException.ThrowIfNull(products);
        ArgumentNullException.ThrowIfNull(contacts);
        ArgumentNullException.ThrowIfNull(priceLists);
        ArgumentNullException.ThrowIfNull(policies);

        _ = RuleFor(q => q.ProductId.Value)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The product id field is required.")
            .MustAsync(async (id, cancellationToken) => await products.ExistsAsync(id!.Value, cancellationToken).ConfigureAwait(false))
            .WithMessage("The selected product id is invalid.")
            .OverridePropertyName("product_id");

        _ = When(q => q.ContactId.Value is not null, () =>
            RuleFor(q => q.ContactId.Value)
                .MustAsync(async (id, cancellationToken) => await contacts.ExistsAsync(id!.Value, cancellationToken).ConfigureAwait(false))
                .WithMessage("The selected contact id is invalid.")
                .OverridePropertyName("contact_id"));

        _ = When(q => q.Quantity.Value is not null, () =>
            RuleFor(q => q.Quantity.Value)
                .Must(quantity => quantity > 0)
                .WithMessage("The quantity field must be greater than 0.")
                .OverridePropertyName("quantity"));

        _ = When(q => q.PriceListId.Value is not null, () =>
            RuleFor(q => q.PriceListId.Value)
                .MustAsync(async (id, cancellationToken) => await priceLists.AnyAsync(l => l.Id == id, cancellationToken).ConfigureAwait(false))
                .WithMessage("The selected price list id is invalid.")
                .OverridePropertyName("price_list_id"));

        _ = When(q => q.DiscountPolicyId.Value is not null, () =>
            RuleFor(q => q.DiscountPolicyId.Value)
                .MustAsync(async (id, cancellationToken) => await policies.AnyAsync(p => p.Id == id, cancellationToken).ConfigureAwait(false))
                .WithMessage("The selected discount policy id is invalid.")
                .OverridePropertyName("discount_policy_id"));

        _ = When(q => q.OrderAmount.Value is not null, () =>
            RuleFor(q => q.OrderAmount.Value)
                .Must(amount => amount >= 0)
                .WithMessage("The order amount field must be at least 0.")
                .OverridePropertyName("order_amount"));
    }
}
