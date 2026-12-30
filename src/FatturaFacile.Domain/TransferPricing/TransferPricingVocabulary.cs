// <copyright file="TransferPricingVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.TransferPricing;

/// <summary>The codes of the transfer pricing module; the client translates them.</summary>
public static class TransferPricingVocabulary
{
    /// <summary>The status of a new agreement.</summary>
    public const string Draft = "DRAFT";

    /// <summary>The status of an agreement that runs can use.</summary>
    public const string Active = "ACTIVE";

    /// <summary>The status of a suspended agreement.</summary>
    public const string Suspended = "SUSPENDED";

    /// <summary>Gets the categories of the intercompany services.</summary>
    public static IReadOnlyList<string> ServiceCategories { get; } = ["MANAGEMENT_FEES", "IT", "HR", "R_AND_D", "ROYALTIES", "LOGISTICS", "COMMERCIAL"];

    /// <summary>Gets the OECD transfer pricing methods.</summary>
    public static IReadOnlyList<string> Methods { get; } = ["CUP", "COST_PLUS", "RESALE_MINUS", "TNMM", "PROFIT_SPLIT"];

    /// <summary>Gets the allocation drivers.</summary>
    public static IReadOnlyList<string> AllocationDrivers { get; } = ["IT_USERS", "HEADCOUNT", "REVENUE", "HOURS_LOGGED", "CUSTOM_KEY"];

    /// <summary>Gets the statuses of an agreement.</summary>
    public static IReadOnlyList<string> AgreementStatuses { get; } = [Draft, Active, Suspended, "EXPIRED"];

    /// <summary>Gets the profit level indicators.</summary>
    public static IReadOnlyList<string> ProfitLevelIndicators { get; } = ["ROS", "NET_COST_PLUS", "BERRY_RATIO", "ROCE"];

    /// <summary>Gets the cross-border axes.</summary>
    public static IReadOnlyList<string> JurisdictionAxes { get; } = ["CH_IT", "IT_CH", "DOMESTIC"];

    /// <summary>Gets the run types.</summary>
    public static IReadOnlyList<string> RunTypes { get; } = ["REGULAR", "YEAR_END_ADJUSTMENT"];

    /// <summary>Gets the run statuses.</summary>
    public static IReadOnlyList<string> RunStatuses { get; } = ["DRAFT", "SIMULATED", "APPROVED", "INVOICED", "REVERSED"];

    /// <summary>Gets the treatments of a cost in the cost plus base.</summary>
    public static IReadOnlyList<string> CostClassifications { get; } = ["ELIGIBLE_DIRECT", "ELIGIBLE_INDIRECT", "SHAREHOLDER_COST_EXCLUDED", "PASS_THROUGH_NO_MARKUP"];

    /// <summary>Gets the positions of an indicator against a corridor.</summary>
    public static IReadOnlyList<string> CorridorStatuses { get; } = ["WITHIN_IQR", "WARNING_NEAR_BOUNDARY", "OUT_OF_RANGE_BELOW_Q1", "OUT_OF_RANGE_ABOVE_Q3", "NO_BENCHMARK", "NO_DATA"];

    /// <summary>Gets the statuses of a dossier.</summary>
    public static IReadOnlyList<string> DossierStatuses { get; } = ["GENERATED", "VERIFIED", "LOCKED"];

    /// <summary>Gets the period kinds of a run.</summary>
    public static IReadOnlyList<string> PeriodKinds { get; } = ["MONTHLY", "QUARTERLY", "ANNUAL", "YEAR_END"];

    /// <summary>Gets the currencies of the module.</summary>
    public static IReadOnlyList<string> Currencies { get; } = ["CHF", "EUR"];

    /// <summary>Gets the points of the benefit test checklist, in order.</summary>
    public static IReadOnlyList<string> BenefitChecklist { get; } =
    [
        "service_actually_rendered", "commercial_benefit_demonstrated", "no_duplicate_service", "no_shareholder_activity",
        "cost_base_documented", "driver_certified", "arm_length_markup_documented",
    ];

    /// <summary>Gets the keys a classification rule can match.</summary>
    public static IReadOnlyList<string> RuleMatchKeys { get; } = ["cost_center_id", "nature_type", "source_type", "account_code", "keyword"];

    /// <summary>Gets the indicator tested by default for each method.</summary>
    public static IReadOnlyDictionary<string, string> IndicatorByMethod { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        ["COST_PLUS"] = "NET_COST_PLUS",
        ["TNMM"] = "ROS",
        ["RESALE_MINUS"] = "ROS",
        ["PROFIT_SPLIT"] = "ROCE",
        ["CUP"] = "NET_COST_PLUS",
    };
}
