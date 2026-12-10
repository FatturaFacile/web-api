// <copyright file="PricingRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Catalog;
using FluentValidation.Results;

namespace FatturaFacile.Application.Pricing.Common;

/// <summary>
/// The field rules shared by the pricing forms, worded like the Laravel form requests. Every method adds its failures to a
/// list; a field that was not sent passes unless it is required.
/// </summary>
public static class PricingRules
{
    /// <summary>The highest price a request may send.</summary>
    public const decimal MaxPrice = 99_999_999_999m;

    /// <summary>The longest reason of a change.</summary>
    public const int ReasonMaxLength = 255;

    /// <summary>
    /// Checks a discount cascade ("20+5"): at most 120 characters, numbers separated by "+" with "." or "," decimals.
    /// </summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    public static void Cascade(ICollection<ValidationFailure> failures, string field, Optional<string?> value)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (!value.HasValue || value.Value is null)
        {
            return;
        }

        if (value.Value.Length > DiscountModes.CascadeMaxLength)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must not be greater than {DiscountModes.CascadeMaxLength.ToString(CultureInfo.InvariantCulture)} characters.");
        }
        else if (!DiscountModes.IsValidCascade(NormalizeCascade(value.Value)))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field format is invalid.");
        }
    }

    /// <summary>
    /// Checks a discount mode.
    /// </summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    public static void Mode(ICollection<ValidationFailure> failures, string field, Optional<string?> value) =>
        ContractRules.OneOf(failures, field, value, Presence.Optional, DiscountModes.All);

    /// <summary>
    /// Checks a quantity: greater than zero when sent.
    /// </summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    public static void Quantity(ICollection<ValidationFailure> failures, string field, Optional<decimal?> value) =>
        ContractRules.Amount(failures, field, value, Presence.Optional, min: 0m, max: null, minExclusive: true);

    /// <summary>
    /// Checks a price: 0 to 99999999999.
    /// </summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    /// <param name="presence">Whether the price must be sent.</param>
    public static void Price(ICollection<ValidationFailure> failures, string field, Optional<decimal?> value, Presence presence) =>
        ContractRules.Amount(failures, field, value, presence, min: 0m, max: MaxPrice);

    /// <summary>
    /// Checks that the end of a validity window is not before its start; a missing start fails as in Laravel.
    /// </summary>
    /// <param name="failures">The failures.</param>
    /// <param name="validFrom">The start.</param>
    /// <param name="validTo">The end.</param>
    public static void Window(ICollection<ValidationFailure> failures, Optional<DateOnly?> validFrom, Optional<DateOnly?> validTo)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (validTo.Value is { } to && !(validFrom.Value is { } from && to >= from))
        {
            ContractRules.Add(failures, "valid_to", "The valid to field must be a date after or equal to valid from.");
        }
    }

    /// <summary>
    /// Checks the ISO currency of a record: three characters.
    /// </summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field name.</param>
    /// <param name="value">The value.</param>
    /// <param name="presence">Whether the currency must be sent.</param>
    public static void Currency(ICollection<ValidationFailure> failures, string field, Optional<string?> value, Presence presence)
    {
        ArgumentNullException.ThrowIfNull(failures);
        var known = failures.Count;
        ContractRules.Text(failures, field, value, presence, maxLength: 3);
        if (failures.Count != known || value.Value is null)
        {
            return;
        }

        if (value.Value.Length != 3)
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be 3 characters.");
        }
    }

    /// <summary>
    /// Makes a cascade typed with decimal commas storable ("10,5+5" becomes "10.5+5").
    /// </summary>
    /// <param name="cascade">The cascade.</param>
    /// <returns>The cascade with decimal points.</returns>
    public static string NormalizeCascade(string cascade)
    {
        ArgumentNullException.ThrowIfNull(cascade);
        return cascade.Replace(',', '.');
    }

    /// <summary>
    /// Makes an optional cascade storable.
    /// </summary>
    /// <param name="cascade">The cascade, or <see langword="null"/>.</param>
    /// <returns>The cascade with decimal points, or <see langword="null"/>.</returns>
    public static string? NormalizeCascade(Optional<string?> cascade) =>
        cascade.Value is { } text ? NormalizeCascade(text) : null;
}
