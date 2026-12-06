// <copyright file="ResolvePriceQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Catalog.PriceLists;

/// <summary>
/// Validates <see cref="ResolvePriceQuery"/>: the product is required and must exist, the contact must exist and the
/// quantity must be greater than zero.
/// </summary>
public sealed class ResolvePriceQueryValidator : AbstractValidator<ResolvePriceQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ResolvePriceQueryValidator"/> class.
    /// </summary>
    /// <param name="products">The product lookup.</param>
    /// <param name="contacts">The contact lookup.</param>
    public ResolvePriceQueryValidator(IProductLookup products, IContactPricingLookup contacts)
    {
        ArgumentNullException.ThrowIfNull(products);
        ArgumentNullException.ThrowIfNull(contacts);

        _ = RuleFor(q => q.ProductId.Value)
            .NotNull()
            .WithMessage("The product id field is required.")
            .MustAsync(async (id, cancellationToken) =>
                id is not { } productId || await products.ExistsAsync(productId, cancellationToken).ConfigureAwait(false))
            .WithMessage("The selected product id is invalid.")
            .OverridePropertyName("product_id");

        _ = When(q => q.ContactId.Value is not null, () =>
            RuleFor(q => q.ContactId.Value)
                .MustAsync(async (id, cancellationToken) =>
                    id is not { } contactId || await contacts.ExistsAsync(contactId, cancellationToken).ConfigureAwait(false))
                .WithMessage("The selected contact id is invalid.")
                .OverridePropertyName("contact_id"));

        _ = When(q => q.Quantity.Value is not null, () =>
            RuleFor(q => q.Quantity.Value)
                .Must(quantity => quantity > 0)
                .WithMessage("The quantity field must be greater than 0.")
                .OverridePropertyName("quantity"));
    }
}
