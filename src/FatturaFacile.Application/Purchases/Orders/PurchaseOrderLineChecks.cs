// <copyright file="PurchaseOrderLineChecks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Domain.Purchases;
using FluentValidation;

namespace FatturaFacile.Application.Purchases.Orders;

/// <summary>
/// The line rules of the purchase order requests (Laravel "StorePurchaseOrderRequest"); the error key is
/// "items.{index}.{field}".
/// </summary>
public static class PurchaseOrderLineChecks
{
    /// <summary>
    /// The highest percentage of a tax rate.
    /// </summary>
    public const decimal MaxPercentage = 100m;

    /// <summary>
    /// Checks the lines of a request and reports every violation on the validation context.
    /// </summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <param name="items">The lines.</param>
    /// <param name="context">The validation context receiving the failures.</param>
    /// <param name="products">The product lookup.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when every line was checked.</returns>
    public static Task ValidateAsync<T>(
        IReadOnlyList<PurchaseOrderLineInput> items,
        ValidationContext<T> context,
        IProductLookup products,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(products);
        return ValidateCoreAsync(items, context, products, cancellationToken);
    }

    private static async Task ValidateCoreAsync<T>(
        IReadOnlyList<PurchaseOrderLineInput> items,
        ValidationContext<T> context,
        IProductLookup products,
        CancellationToken cancellationToken)
    {
        for (var index = 0; index < items.Count; index++)
        {
            var key = "items." + index.ToString(CultureInfo.InvariantCulture);
            var item = items[index];
            if (item.ProductId is { } productId && !await products.ExistsAsync(productId, cancellationToken).ConfigureAwait(false))
            {
                context.AddFailure(key + ".product_id", $"The selected {key}.product_id is invalid.");
            }

            CheckDescription(context, key, item.Description);
            CheckNumber(context, key + ".quantity", item.Quantity, new NumberRule(Min: 0m, Max: null, MinExclusive: true));
            CheckNumber(context, key + ".unit_price", item.UnitPrice, new NumberRule(Min: 0m, Max: null, MinExclusive: false));
            CheckNumber(context, key + ".tax_rate", item.TaxRate, new NumberRule(Min: 0m, Max: MaxPercentage, MinExclusive: false));
        }
    }

    private static void CheckDescription<T>(ValidationContext<T> context, string key, string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            context.AddFailure(key + ".description", $"The {key}.description field is required.");
        }
        else if (description.Length > PurchaseOrderItem.DescriptionMaxLength)
        {
            context.AddFailure(
                key + ".description",
                $"The {key}.description field must not be greater than {PurchaseOrderItem.DescriptionMaxLength.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }

    private static void CheckNumber<T>(ValidationContext<T> context, string path, decimal? value, NumberRule rule)
    {
        var (min, max, minExclusive) = rule;
        if (value is not { } number)
        {
            context.AddFailure(path, $"The {path} field is required.");
            return;
        }

        if (minExclusive ? number <= min : number < min)
        {
            var wording = minExclusive ? "greater than" : "at least";
            context.AddFailure(path, $"The {path} field must be {wording} {min.ToString(CultureInfo.InvariantCulture)}.");
        }
        else if (max is { } limit && number > limit)
        {
            context.AddFailure(path, $"The {path} field must not be greater than {limit.ToString(CultureInfo.InvariantCulture)}.");
        }
    }

    private readonly record struct NumberRule(decimal Min, decimal? Max, bool MinExclusive);
}
