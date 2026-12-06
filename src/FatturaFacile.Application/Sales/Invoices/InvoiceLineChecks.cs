// <copyright file="InvoiceLineChecks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// The line rules of the invoice request (Laravel "StoreInvoiceRequest"): the error key is "items.{index}.{field}".
/// </summary>
public static partial class InvoiceLineChecks
{
    /// <summary>
    /// The highest percentage of a tax rate or a discount.
    /// </summary>
    public const decimal MaxPercentage = 100m;

    /// <summary>
    /// The length of a country code.
    /// </summary>
    public const int CountryLength = 2;

    [GeneratedRegex(@"^\d{6}(\d{2}(\d{2})?)?$", RegexOptions.ExplicitCapture | RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex TaricPattern { get; }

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
        IReadOnlyList<InvoiceLineInput> items,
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
        IReadOnlyList<InvoiceLineInput> items,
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
            CheckNumber(context, key + ".quantity", item.Quantity, new NumberRule(Required: true, Min: 0m, Max: null, MinExclusive: true));
            CheckNumber(context, key + ".unit_price", item.UnitPrice, new NumberRule(Required: true, Min: 0m, Max: null, MinExclusive: false));
            CheckNumber(context, key + ".tax_rate", item.TaxRate, new NumberRule(Required: true, Min: 0m, Max: MaxPercentage, MinExclusive: false));
            CheckNumber(context, key + ".discount_percentage", item.DiscountPercentage, new NumberRule(Required: false, Min: 0m, Max: MaxPercentage, MinExclusive: false));
            CheckCustoms(context, key, item);
            CheckCompetence(context, key, item);
        }
    }

    private static void CheckDescription<T>(ValidationContext<T> context, string key, string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            context.AddFailure(key + ".description", $"The {key}.description field is required.");
        }
        else if (description.Length > InvoiceItem.DescriptionMaxLength)
        {
            context.AddFailure(
                key + ".description",
                $"The {key}.description field must not be greater than {InvoiceItem.DescriptionMaxLength.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }

    private static void CheckCustoms<T>(ValidationContext<T> context, string key, InvoiceLineInput item)
    {
        if (item.TaricCode is not null && !TaricPattern.IsMatch(item.TaricCode))
        {
            context.AddFailure(key + ".taric_code", $"The {key}.taric_code field format is invalid.");
        }

        if (item.CountryOfOrigin is not null && item.CountryOfOrigin.Length != CountryLength)
        {
            context.AddFailure(key + ".country_of_origin", $"The {key}.country_of_origin field must be {CountryLength.ToString(CultureInfo.InvariantCulture)} characters.");
        }

        if (item.OriginType is not (null or InvoiceItem.OriginPreferential or InvoiceItem.OriginNonPreferential))
        {
            context.AddFailure(key + ".origin_type", $"The selected {key}.origin_type is invalid.");
        }

        if (item.MadeInLabel is { Length: > InvoiceItem.MadeInLabelMaxLength })
        {
            context.AddFailure(
                key + ".made_in_label",
                $"The {key}.made_in_label field must not be greater than {InvoiceItem.MadeInLabelMaxLength.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }

    private static void CheckCompetence<T>(ValidationContext<T> context, string key, InvoiceLineInput item)
    {
        var start = item.CompetenceStartDate;
        var end = item.CompetenceEndDate;
        if (start is not null && end is null)
        {
            context.AddFailure(key + ".competence_end_date", $"The {key}.competence_end_date field is required when {key}.competence_start_date is present.");
        }
        else if (end is not null && start is null)
        {
            context.AddFailure(key + ".competence_start_date", $"The {key}.competence_start_date field is required when {key}.competence_end_date is present.");
        }
        else if (start is { } first && end is { } last && last < first)
        {
            context.AddFailure(key + ".competence_end_date", $"The {key}.competence_end_date field must be a date after or equal to {key}.competence_start_date.");
        }
    }

    private static void CheckNumber<T>(ValidationContext<T> context, string path, decimal? value, NumberRule rule)
    {
        var (required, min, max, minExclusive) = rule;
        if (value is not { } number)
        {
            if (required)
            {
                context.AddFailure(path, $"The {path} field is required.");
            }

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

    private readonly record struct NumberRule(bool Required, decimal Min, decimal? Max, bool MinExclusive);
}
