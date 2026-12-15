// <copyright file="ExchangeRateTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Settings;

/// <summary>The kinds of exchange rate (Laravel "RateType").</summary>
public static class ExchangeRateTypes
{
    /// <summary>The reference (middle) rate.</summary>
    public const string Mid = "mid";

    /// <summary>The buying rate.</summary>
    public const string Buy = "buy";

    /// <summary>The selling rate.</summary>
    public const string Sell = "sell";

    /// <summary>A rate agreed in a contract.</summary>
    public const string Contract = "contract";

    /// <summary>The monthly average of the Swiss tax administration.</summary>
    public const string VatEstvMonthly = "vat_estv_monthly";

    /// <summary>The closing rate of a period.</summary>
    public const string Closing = "closing";

    /// <summary>Gets every rate type.</summary>
    public static IReadOnlyList<string> All { get; } = [Mid, Buy, Sell, Contract, VatEstvMonthly, Closing];
}
