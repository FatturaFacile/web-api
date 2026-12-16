// <copyright file="CurrencyVatPolicy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Settings;

namespace FatturaFacile.Application.Currencies.Settings;

/// <summary>
/// The rules of the VAT rate method of a country (Laravel "FxVatConversionPolicy"): a Swiss or Liechtenstein company chooses between
/// the monthly rate of the tax administration and the daily rate and keeps its choice for at least three months; any other company
/// chooses between the ECB rate and the daily rate and changes it freely.
/// </summary>
public static class CurrencyVatPolicy
{
    /// <summary>The months a Swiss company keeps its VAT rate method.</summary>
    public const int MinimumRetentionMonths = 3;

    /// <summary>Tells whether a country follows the Swiss rules.</summary>
    /// <param name="country">The ISO country code.</param>
    /// <returns><see langword="true"/> for Switzerland and Liechtenstein.</returns>
    public static bool IsSwiss(string? country) =>
        string.Equals(country, "CH", StringComparison.OrdinalIgnoreCase) || string.Equals(country, "LI", StringComparison.OrdinalIgnoreCase);

    /// <summary>Gets the methods a country may use, the default first.</summary>
    /// <param name="country">The ISO country code.</param>
    /// <returns>The methods.</returns>
    public static IReadOnlyList<string> AllowedMethods(string? country) =>
        IsSwiss(country) ? [CurrencyVatRateMethods.EstvMonthly, CurrencyVatRateMethods.Daily] : [CurrencyVatRateMethods.Ecb, CurrencyVatRateMethods.Daily];

    /// <summary>Tells whether the method may change now.</summary>
    /// <param name="country">The ISO country code.</param>
    /// <param name="lastChange">When the method last changed, if ever.</param>
    /// <param name="now">The current instant.</param>
    /// <returns><see langword="true"/> when the change is allowed.</returns>
    public static bool CanChange(string? country, DateTime? lastChange, DateTime now) =>
        !IsSwiss(country) || lastChange is null || lastChange.Value.AddMonths(MinimumRetentionMonths) <= now;
}
