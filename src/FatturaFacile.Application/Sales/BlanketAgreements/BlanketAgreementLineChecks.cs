// <copyright file="BlanketAgreementLineChecks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.BlanketAgreements;

/// <summary>
/// Validates the lines of a blanket agreement request with the rules of Laravel "BlanketAgreementRequest"; the failures are
/// reported as "lines.{index}.{field}".
/// </summary>
public static class BlanketAgreementLineChecks
{
    private const decimal MaxPercentage = 100m;

    /// <summary>
    /// Validates the lines.
    /// </summary>
    /// <typeparam name="T">The type of the validated command.</typeparam>
    /// <param name="lines">The lines of the request.</param>
    /// <param name="context">The validation context the failures are added to.</param>
    /// <param name="products">The product lookup.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when every line was checked.</returns>
    public static Task ValidateAsync<T>(
        IReadOnlyList<BlanketAgreementLineInput> lines,
        ValidationContext<T> context,
        IProductLookup products,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(products);
        return ValidateCoreAsync(lines, context, products, cancellationToken);
    }

    private static async Task ValidateCoreAsync<T>(
        IReadOnlyList<BlanketAgreementLineInput> lines,
        ValidationContext<T> context,
        IProductLookup products,
        CancellationToken cancellationToken)
    {
        for (var index = 0; index < lines.Count; index++)
        {
            var key = "lines." + index.ToString(CultureInfo.InvariantCulture);
            var line = lines[index];
            if (line.ProductId is { } productId && !await products.ExistsAsync(productId, cancellationToken).ConfigureAwait(false))
            {
                context.AddFailure(key + ".product_id", $"The selected {Label(key + ".product_id")} is invalid.");
            }

            CheckText(context, key + ".description", line.Description, BlanketAgreementLine.DescriptionMaxLength, required: true);
            CheckText(context, key + ".unit_of_measure", line.UnitOfMeasure, BlanketAgreementLine.UomMaxLength, required: false);
            CheckNumber(context, key + ".target_quantity", line.TargetQuantity, required: false, max: null);
            CheckNumber(context, key + ".unit_price", line.UnitPrice, required: true, max: null);
            CheckNumber(context, key + ".discount_percent", line.DiscountPercent, required: false, max: MaxPercentage);
            CheckNumber(context, key + ".tax_rate", line.TaxRate, required: true, max: MaxPercentage);
            CheckNumber(context, key + ".target_amount", line.TargetAmount, required: false, max: null);
        }
    }

    private static string Label(string key) => key.Replace('_', ' ');

    private static void CheckText<T>(ValidationContext<T> context, string key, string? value, int max, bool required)
    {
        if (required && string.IsNullOrWhiteSpace(value))
        {
            context.AddFailure(key, $"The {Label(key)} field is required when lines is present.");
        }
        else if (value is { } text && text.Length > max)
        {
            context.AddFailure(key, $"The {Label(key)} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }

    private static void CheckNumber<T>(ValidationContext<T> context, string key, decimal? value, bool required, decimal? max)
    {
        if (value is not { } number)
        {
            if (required)
            {
                context.AddFailure(key, $"The {Label(key)} field is required when lines is present.");
            }

            return;
        }

        if (number < 0m)
        {
            context.AddFailure(key, $"The {Label(key)} field must be at least 0.");
        }
        else if (max is { } limit && number > limit)
        {
            context.AddFailure(key, $"The {Label(key)} field must not be greater than {limit.ToString(CultureInfo.InvariantCulture)}.");
        }
    }
}
