// <copyright file="DssVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The closed lists of the executive decision support system.</summary>
public static class DssVocabulary
{
    /// <summary>The default reporting currency.</summary>
    public const string Chf = "CHF";

    /// <summary>The year to date preset, the default.</summary>
    public const string YearToDate = "YTD";

    /// <summary>The custom period preset.</summary>
    public const string Custom = "CUSTOM";

    /// <summary>The prior year baseline, the default.</summary>
    public const string PriorYear = "PRIOR_YEAR";

    /// <summary>The prior period baseline.</summary>
    public const string PriorPeriod = "PRIOR_PERIOD";

    /// <summary>The budget baseline.</summary>
    public const string Budget = "BUDGET";

    /// <summary>The customer dimension.</summary>
    public const string Customer = "customer";

    /// <summary>The product dimension.</summary>
    public const string Product = "product";

    /// <summary>The channel dimension.</summary>
    public const string Channel = "channel";

    /// <summary>The cost center dimension.</summary>
    public const string CostCenter = "cost_center";

    /// <summary>The legal entity dimension.</summary>
    public const string LegalEntity = "legal_entity";

    /// <summary>The PDF board pack.</summary>
    public const string Pdf = "pdf";

    /// <summary>The XLSX board pack.</summary>
    public const string Xlsx = "xlsx";

    /// <summary>The largest page of a drill-down.</summary>
    public const int MaxPageSize = 200;

    /// <summary>The largest number of rows of a profitability matrix.</summary>
    public const int MaxRows = 500;

    /// <summary>Gets the reporting currencies.</summary>
    public static IReadOnlyList<string> Currencies { get; } = [Chf, "EUR"];

    /// <summary>Gets the period presets.</summary>
    public static IReadOnlyList<string> Presets { get; } = ["MTD", "QTD", YearToDate, "L12M", Custom];

    /// <summary>Gets the comparison baselines.</summary>
    public static IReadOnlyList<string> Baselines { get; } = [PriorPeriod, PriorYear, Budget];

    /// <summary>Gets the dimensions of the profitability matrix.</summary>
    public static IReadOnlyList<string> Dimensions { get; } = [Customer, Product, Channel, CostCenter, LegalEntity];

    /// <summary>Gets the metrics of a drill-down.</summary>
    public static IReadOnlyList<string> Metrics { get; } = ["revenue", "cogs", "opex", "depreciation", "cash", "receivable", "payable", "inventory"];

    /// <summary>Gets the entity types that narrow a drill-down.</summary>
    public static IReadOnlyList<string> EntityTypes { get; } = [Customer, CostCenter, LegalEntity];

    /// <summary>Gets the board pack formats.</summary>
    public static IReadOnlyList<string> Formats { get; } = [Pdf, Xlsx];

    /// <summary>Gets the locales of the board pack.</summary>
    public static IReadOnlyList<string> Locales { get; } = ["it-CH", "de-CH", "fr-CH", "en", "it-IT"];
}
