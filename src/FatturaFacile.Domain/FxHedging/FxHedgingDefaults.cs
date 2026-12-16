// <copyright file="FxHedgingDefaults.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FxHedging;

/// <summary>
/// The reference values of the module that Laravel keeps in "config/fx_hedging.php": the money market rates of the interest rate parity
/// fallback, the hedge ratio policy, the dollar-offset corridor and the sensitivity presets.
/// </summary>
public static class FxHedgingDefaults
{
    /// <summary>The Swiss jurisdiction.</summary>
    public const string Switzerland = "CH";

    /// <summary>The Italian jurisdiction, the default of a company without a country.</summary>
    public const string Italy = "IT";

    /// <summary>The currency a company reports in when it has none.</summary>
    public const string DefaultReportingCurrency = "EUR";

    /// <summary>Gets the lowest percentage of the net exposure the policy wants covered.</summary>
    public const decimal HedgeMinRatio = 60m;

    /// <summary>Gets the highest percentage of the net exposure the policy allows to cover.</summary>
    public const decimal HedgeMaxRatio = 100m;

    /// <summary>Gets the lower bound of the dollar-offset corridor, in percent.</summary>
    public const decimal EffectivenessLow = 80m;

    /// <summary>Gets the upper bound of the dollar-offset corridor, in percent.</summary>
    public const decimal EffectivenessHigh = 125m;

    /// <summary>Gets the rate of the deferred taxes on the cash flow hedge reserve under OIC 32 (the IRES rate), in percent.</summary>
    public const decimal ItalyReserveDeferredTaxRate = 24m;

    /// <summary>Gets the Swiss withholding tax (Verrechnungssteuer) on a hidden profit distribution and on securities income, in percent.</summary>
    public const decimal SwissWithholdingTaxRate = 35m;

    /// <summary>Gets the percentage points below the safe harbour rate that are still accepted.</summary>
    public const decimal SwissSafeHarbourTolerance = 0m;

    /// <summary>Gets the Italian withholding on the interest of government bonds, in percent.</summary>
    public const decimal ItalyGovernmentBondWithholding = 12.5m;

    /// <summary>Gets the Italian withholding on the income of the other securities, in percent.</summary>
    public const decimal ItalyOtherSecuritiesWithholding = 26m;

    /// <summary>Gets the Italian withholding on the intercompany interest paid to a non-resident company that is not associated, in percent.</summary>
    public const decimal ItalyNonResidentInterestWithholding = 26m;

    /// <summary>Gets the days of the year the safe harbour check of one day of interest uses (Laravel "CashPoolService::DAY").</summary>
    public const decimal DayYearFraction = 0.0027397260m;

    /// <summary>Gets the jurisdictions that have a rule set (OIC 32 for Italy, Swiss GAAP FER 27 for Switzerland).</summary>
    public static IReadOnlyList<string> Jurisdictions { get; } = [Italy, Switzerland];

    /// <summary>Gets the currencies the screens offer.</summary>
    public static IReadOnlyList<string> Currencies { get; } = ["CHF", "EUR", "USD", "GBP"];

    /// <summary>Gets the spot shocks of the sensitivity simulation, in percent.</summary>
    public static IReadOnlyList<decimal> SensitivityPresets { get; } = [-5m, -1m, 1m, 5m];

    /// <summary>Gets the money market rate of a currency in percent per year, zero for an unknown one.</summary>
    /// <param name="currency">The currency.</param>
    /// <returns>The rate.</returns>
    public static decimal InterestRate(string currency)
    {
        ArgumentNullException.ThrowIfNull(currency);
        return currency.ToUpperInvariant() switch
        {
            "CHF" => 0.50m,
            "EUR" => 2.00m,
            "USD" or "GBP" => 4.00m,
            _ => 0m,
        };
    }
}
