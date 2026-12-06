// <copyright file="RfqRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// The request rules the RFQ commands share (Laravel "StoreRfqRequest", "UpdateRfqRequest" and the other RFQ form requests).
/// </summary>
public static class RfqRules
{
    /// <summary>
    /// The longest title.
    /// </summary>
    public const int TitleMaxLength = 255;

    /// <summary>
    /// The longest description or technical specification.
    /// </summary>
    public const int DescriptionMaxLength = 5000;

    /// <summary>
    /// The longest note.
    /// </summary>
    public const int NotesMaxLength = 2000;

    /// <summary>
    /// The longest incoterms code.
    /// </summary>
    public const int IncotermsMaxLength = 16;

    /// <summary>
    /// The length of a currency code.
    /// </summary>
    public const int CurrencyLength = 3;

    private const int LineDescriptionMaxLength = 255;
    private const int CodeMaxLength = 100;
    private const int UomMaxLength = 20;
    private const int MaxWeight = 100;

    /// <summary>
    /// Adds a failure when a text is longer than allowed.
    /// </summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The request field.</param>
    /// <param name="value">The text.</param>
    /// <param name="limit">The longest allowed length.</param>
    public static void MaxLength<T>(ValidationContext<T> context, string field, string? value, int limit)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (value is not null && value.Length > limit)
        {
            context.AddFailure(field, $"The {Label(field)} field must not be greater than {limit.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }

    /// <summary>
    /// Adds a failure when a currency code does not have exactly three characters.
    /// </summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The request field.</param>
    /// <param name="value">The currency code, if any.</param>
    public static void Currency<T>(ValidationContext<T> context, string field, string? value)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (value is not null && value.Length != CurrencyLength)
        {
            context.AddFailure(field, $"The {Label(field)} field must be {CurrencyLength.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }

    /// <summary>
    /// Validates the evaluation weights: each weight of 0 to 100, the price, lead time and rating weights required, and the
    /// total (with the payment terms weight only when <paramref name="countPayment"/>) equal to 100.
    /// </summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="input">The weights, if sent.</param>
    /// <param name="countPayment">Whether the payment terms weight counts in the total.</param>
    public static void Weights<T>(ValidationContext<T> context, RfqWeightsInput? input, bool countPayment)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (input is null)
        {
            return;
        }

        var failed = false;
        foreach (var (field, value, required) in new (string, int?, bool)[]
        {
            ("price_weight", input.PriceWeight, true),
            ("lead_time_weight", input.LeadTimeWeight, true),
            ("supplier_rating_weight", input.SupplierRatingWeight, true),
            ("payment_terms_weight", input.PaymentTermsWeight, false),
        })
        {
            var key = "evaluation_weights." + field;
            if (value is null && required)
            {
                context.AddFailure(key, $"The {Label(key)} field is required when evaluation weights is present.");
                failed = true;
            }
            else if (value is < 0 or > MaxWeight)
            {
                context.AddFailure(key, $"The {Label(key)} field must be between 0 and {MaxWeight.ToString(CultureInfo.InvariantCulture)}.");
                failed = true;
            }
        }

        var sum = (input.PriceWeight ?? 0) + (input.LeadTimeWeight ?? 0) + (input.SupplierRatingWeight ?? 0) + (countPayment ? input.PaymentTermsWeight ?? 0 : 0);
        if (!failed && sum != MaxWeight)
        {
            context.AddFailure("evaluation_weights", "Evaluation weights must sum to 100.");
        }
    }

    /// <summary>
    /// Validates the lines of an RFQ request.
    /// </summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="items">The lines.</param>
    public static void Lines<T>(ValidationContext<T> context, IReadOnlyList<RfqLineInput> items)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(items);
        if (items.Count == 0)
        {
            context.AddFailure("lines", "The lines field must have at least 1 items.");
            return;
        }

        for (var index = 0; index < items.Count; index++)
        {
            var key = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
            var line = items[index];
            if (string.IsNullOrWhiteSpace(line.Description))
            {
                context.AddFailure(key + "description", "The description field is required.");
            }

            MaxLength(context, key + "description", line.Description, LineDescriptionMaxLength);
            MaxLength(context, key + "technical_specifications", line.TechnicalSpecifications, DescriptionMaxLength);
            MaxLength(context, key + "custom_item_code", line.CustomItemCode, CodeMaxLength);
            MaxLength(context, key + "internal_sku", line.InternalSku, CodeMaxLength);
            MaxLength(context, key + "unit_of_measure", line.Uom, UomMaxLength);
            if (line.Quantity is null)
            {
                context.AddFailure(key + "quantity", "The quantity field is required.");
            }
            else if (line.Quantity <= 0m)
            {
                context.AddFailure(key + "quantity", "The quantity field must be greater than 0.");
            }

            if (line.TargetUnitPrice is < 0m)
            {
                context.AddFailure(key + "target_unit_price", "The target unit price field must be at least 0.");
            }
        }
    }

    private static string Label(string field) => field.Replace('_', ' ').Replace('.', ' ');
}
