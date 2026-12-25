// <copyright file="GroupConsolidationVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.GroupConsolidation;

/// <summary>The codes of the group consolidation module, as the frontend sends and translates them.</summary>
public static class GroupConsolidationVocabulary
{
    /// <summary>A perimeter that has not been translated yet.</summary>
    public const string StatusDraft = "draft";

    /// <summary>A perimeter whose packages are translated.</summary>
    public const string StatusTranslated = "translated";

    /// <summary>A perimeter whose eliminations are posted.</summary>
    public const string StatusEliminated = "eliminated";

    /// <summary>A perimeter that is closed to changes.</summary>
    public const string StatusFinalized = "finalized";

    /// <summary>Line by line consolidation.</summary>
    public const string MethodFull = "full_100";

    /// <summary>Proportional consolidation.</summary>
    public const string MethodProportional = "proportional";

    /// <summary>Equity method.</summary>
    public const string MethodEquity = "equity_method";

    /// <summary>Goodwill that is amortized.</summary>
    public const string GoodwillAmortize = "amortize";

    /// <summary>Goodwill that is only tested for impairment.</summary>
    public const string GoodwillImpairmentOnly = "impairment_only";

    /// <summary>IFRS 10.</summary>
    public const string StandardIfrs = "ifrs_10";

    /// <summary>The historical rate of the equity of one entity.</summary>
    public const string RateHistorical = "historical";

    /// <summary>Gets the accounting standards.</summary>
    public static IReadOnlyList<string> Standards { get; } = ["oic_17", "swiss_gaap_fer_30", StandardIfrs];

    /// <summary>Gets the perimeter statuses.</summary>
    public static IReadOnlyList<string> Statuses { get; } = [StatusDraft, StatusTranslated, StatusEliminated, StatusFinalized];

    /// <summary>Gets the presentation currencies.</summary>
    public static IReadOnlyList<string> PresentationCurrencies { get; } = ["CHF", "EUR"];

    /// <summary>Gets the functional currencies of an entity.</summary>
    public static IReadOnlyList<string> NodeCurrencies { get; } = ["CHF", "EUR", "USD", "GBP"];

    /// <summary>Gets the consolidation methods.</summary>
    public static IReadOnlyList<string> Methods { get; } = [MethodFull, MethodProportional, MethodEquity];

    /// <summary>Gets the natures of an account.</summary>
    public static IReadOnlyList<string> Natures { get; } = ["asset", "liability", "equity", "revenue", "expense"];

    /// <summary>Gets the phases of the consolidation journals.</summary>
    public static IReadOnlyList<string> Phases { get; } =
    [
        "phase_1_reciprocal",
        "phase_1_in_transit_fx",
        "phase_2_upi_inventory",
        "phase_2_upi_fixed_assets",
        "phase_2_deferred_tax",
        "phase_3_equity_investment",
        "phase_3_goodwill_amortization",
        "phase_3_minority_interest",
        "gaap_adjustment",
    ];

    /// <summary>Gets the intercompany tags of a package line.</summary>
    public static IReadOnlyList<string> IcTags { get; } =
    [
        "ic_receivable",
        "ic_payable",
        "ic_loan_receivable",
        "ic_loan_payable",
        "ic_interest_income",
        "ic_interest_expense",
        "ic_revenue",
        "ic_purchase",
        "ic_dividend_income",
        "ic_dividend_paid",
        "ic_in_transit",
    ];

    /// <summary>Gets the kinds of exchange rate.</summary>
    public static IReadOnlyList<string> RateTypes { get; } = ["closing", "average", RateHistorical, "opening"];

    /// <summary>Gets the kinds of intercompany lot.</summary>
    public static IReadOnlyList<string> LotKinds { get; } = ["inventory", "fixed_asset"];

    /// <summary>Gets the goodwill policies.</summary>
    public static IReadOnlyList<string> GoodwillPolicies { get; } = [GoodwillAmortize, GoodwillImpairmentOnly];

    /// <summary>Gets the statement sections of the group chart of accounts.</summary>
    public static IReadOnlyList<string> Sections { get; } =
    [
        "cash",
        "receivables",
        "inventory",
        "other_assets",
        "fixed_assets",
        "intangibles",
        "investments",
        "payables",
        "loans",
        "tax_liabilities",
        "provisions",
        "other_liabilities",
        "equity",
        "nci",
        "revenue",
        "cost_of_sales",
        "operating_costs",
        "financial",
        "taxes",
        "nci_allocation",
    ];

    /// <summary>Gets the countries offered for an entity.</summary>
    public static IReadOnlyList<string> Countries { get; } =
    [
        "CH", "IT", "AT", "BE", "BG", "CY", "CZ", "DE", "DK", "EE", "ES", "FI", "FR", "GB", "GR", "HR", "HU", "IE", "LI", "LT", "LU", "LV", "MT", "NL",
        "NO", "PL", "PT", "RO", "SE", "SI", "SK", "US",
    ];
}
