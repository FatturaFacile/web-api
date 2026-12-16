// <copyright file="CurrencyVatRateMethods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Settings;

/// <summary>The rates the VAT of a foreign currency document is converted with.</summary>
public static class CurrencyVatRateMethods
{
    /// <summary>The ECB reference rate of the day.</summary>
    public const string Ecb = "ecb";

    /// <summary>The daily rate.</summary>
    public const string Daily = "daily";

    /// <summary>The monthly average of the Swiss tax administration.</summary>
    public const string EstvMonthly = "estv_monthly";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Ecb, Daily, EstvMonthly];
}
