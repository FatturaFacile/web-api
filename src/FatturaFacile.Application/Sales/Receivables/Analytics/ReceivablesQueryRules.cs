// <copyright file="ReceivablesQueryRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// The validation rules and the value normalization shared by the receivables analytics requests (Laravel
/// "ReceivablesQueryRequest" and "ReceivablesAgingRequest"): the customer must belong to the tenant, a currency is an ISO code
/// of three letters and a date is written "yyyy-MM-dd".
/// </summary>
public static class ReceivablesQueryRules
{
    /// <summary>The length of an ISO currency code.</summary>
    public const int CurrencyLength = 3;

    private const string DateFormat = "yyyy-MM-dd";

    /// <summary>
    /// Reads a date written "yyyy-MM-dd".
    /// </summary>
    /// <param name="value">The text.</param>
    /// <param name="date">The date.</param>
    /// <returns><see langword="true"/> when the text is a valid date.</returns>
    public static bool TryParseDate(string? value, out DateOnly date) =>
        DateOnly.TryParseExact(value?.Trim(), DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out date);

    /// <summary>
    /// Normalizes a currency filter.
    /// </summary>
    /// <param name="currency">The raw value.</param>
    /// <returns>The upper case code, or <see langword="null"/> when the value is empty.</returns>
    public static string? NormalizeCurrency(string? currency) =>
        string.IsNullOrWhiteSpace(currency) ? null : currency.Trim().ToUpperInvariant();

    /// <summary>
    /// Reads an optional date.
    /// </summary>
    /// <param name="value">The raw value, validated beforehand.</param>
    /// <returns>The date, or <see langword="null"/> when the value is empty.</returns>
    public static DateOnly? ReadDate(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : DateOnly.ParseExact(value.Trim(), DateFormat, CultureInfo.InvariantCulture);

    /// <summary>
    /// Requires the optional currency to be an ISO code of three characters.
    /// </summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <returns>The rule options.</returns>
    public static IRuleBuilderOptions<T, string?> ValidCurrency<T>(this IRuleBuilder<T, string?> rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        return rule
            .Must(value => string.IsNullOrWhiteSpace(value) || value.Trim().Length == CurrencyLength)
            .WithMessage("The currency field must be 3 characters.")
            .OverridePropertyName("currency");
    }

    /// <summary>
    /// Requires the optional customer to belong to the tenant.
    /// </summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="contacts">The contacts of the tenant.</param>
    /// <returns>The rule options.</returns>
    public static IRuleBuilderOptions<T, Guid?> ExistingCustomer<T>(this IRuleBuilder<T, Guid?> rule, IRepository<Contact> contacts)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(contacts);
        return rule
            .MustAsync(async (id, cancellationToken) =>
                id is not { } customerId || await contacts.AnyAsync(c => c.Id == customerId, cancellationToken).ConfigureAwait(false))
            .WithMessage("The selected customer id is invalid.")
            .OverridePropertyName("customer_id");
    }

    /// <summary>
    /// Requires the optional text to be a date written "yyyy-MM-dd".
    /// </summary>
    /// <typeparam name="T">The request type.</typeparam>
    /// <param name="rule">The rule builder.</param>
    /// <param name="field">The snake case name of the field.</param>
    /// <returns>The rule options.</returns>
    public static IRuleBuilderOptions<T, string?> ValidDate<T>(this IRuleBuilder<T, string?> rule, string field)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentException.ThrowIfNullOrWhiteSpace(field);
        return rule
            .Must(value => string.IsNullOrWhiteSpace(value) || TryParseDate(value, out _))
            .WithMessage($"The {field.Replace('_', ' ')} field must be a valid date.")
            .OverridePropertyName(field);
    }
}
