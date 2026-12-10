// <copyright file="PriceListItemRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Pricing.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.Pricing.Items;

/// <summary>
/// The rules of the fields of a price list item (Laravel "PriceListItemRequest" and "BulkPriceListItemsRequest").
/// </summary>
/// <param name="products">The product lookup.</param>
public sealed class PriceListItemRules(IProductLookup products)
{
    /// <summary>
    /// Checks the fields of one item and adds the failures, named with the prefix of the row ("items.0.").
    /// </summary>
    /// <param name="failures">The failures.</param>
    /// <param name="prefix">The prefix of the field names, empty for a standalone item.</param>
    /// <param name="fields">The fields.</param>
    /// <param name="presence">Whether the product and the price must be sent.</param>
    /// <param name="standalone">Whether the rules of the standalone save apply (a maximum not below the minimum, a window).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the item is checked.</returns>
    public Task CheckAsync(ICollection<ValidationFailure> failures, string prefix, PriceListItemFields fields, Presence presence, bool standalone, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(prefix);
        ArgumentNullException.ThrowIfNull(fields);
        return CheckCoreAsync(failures, prefix, fields, presence, standalone, cancellationToken);
    }

    private static void CheckQuantities(ICollection<ValidationFailure> failures, string prefix, PriceListItemFields fields, bool standalone)
    {
        PricingRules.Quantity(failures, prefix + "min_quantity", fields.MinQuantity);
        PricingRules.Quantity(failures, prefix + "max_quantity", fields.MaxQuantity);
        if (standalone && fields.MaxQuantity.Value is { } max && fields.MinQuantity.Value is { } min && max < min)
        {
            ContractRules.Add(failures, prefix + "max_quantity", "The max quantity field must be greater than or equal to min quantity.");
        }
    }

    private async Task CheckCoreAsync(ICollection<ValidationFailure> failures, string prefix, PriceListItemFields fields, Presence presence, bool standalone, CancellationToken cancellationToken)
    {
        var productField = prefix + "product_id";
        if (ContractRules.Filled(failures, productField, fields.ProductId, presence)
            && !await products.ExistsAsync(fields.ProductId.Value!.Value, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, productField, $"The selected {ContractRules.Label(productField)} is invalid.");
        }

        PricingRules.Price(failures, prefix + "price", fields.Price, presence);
        CheckQuantities(failures, prefix, fields, standalone);
        PricingRules.Cascade(failures, prefix + "discount_cascade", fields.DiscountCascade);
        PricingRules.Mode(failures, prefix + "discount_mode", fields.DiscountMode);
        if (standalone)
        {
            PricingRules.Window(failures, fields.ValidFrom, fields.ValidTo);
        }
    }
}
