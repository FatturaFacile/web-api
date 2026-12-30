// <copyright file="ToolPayrollWarnings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Payroll;

/// <summary>What makes a result of the payroll tools incomplete or less certain; the web application translates the codes.</summary>
public static class ToolPayrollWarnings
{
    /// <summary>The federal rates of the year are carried over from the year before.</summary>
    public const string FederalRatesUnconfirmed = "federal_rates_unconfirmed";

    /// <summary>No non-occupational accident rate was entered.</summary>
    public const string NbuRateMissing = "nbu_rate_missing";

    /// <summary>The pension amount entered is below the statutory minimum.</summary>
    public const string BvgBelowLegal = "bvg_below_legal";

    /// <summary>No withholding tax tariff of the canton and year was imported.</summary>
    public const string TariffNotImported = "tariff_not_imported";

    /// <summary>The imported tariff has no code for the situation.</summary>
    public const string TariffCodeMissing = "tariff_code_missing";

    /// <summary>The tariff exists only with the other church tax setting, which was used.</summary>
    public const string TariffChurchFallback = "tariff_church_fallback";

    /// <summary>The tariff has fewer children than entered; the highest available number was used.</summary>
    public const string TariffChildrenCapped = "tariff_children_capped";

    /// <summary>The net is before withholding tax because there is no rate.</summary>
    public const string SourceRateMissing = "source_rate_missing";

    /// <summary>No exchange rate was entered, so there are no euro figures.</summary>
    public const string ExchangeRateMissing = "exchange_rate_missing";

    /// <summary>No Italian regional and municipal surcharge was entered.</summary>
    public const string SurchargeMissing = "surcharge_missing";

    /// <summary>The Italian figures of the year are carried over from 2026.</summary>
    public const string ItalianRulesUnconfirmed = "italian_rules_unconfirmed";

    /// <summary>No occupational accident rate was entered.</summary>
    public const string BuRateMissing = "bu_rate_missing";

    /// <summary>No family allowance fund rate was entered.</summary>
    public const string FakRateMissing = "fak_rate_missing";
}
