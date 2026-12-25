// <copyright file="ConsolidationVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The closed vocabularies of the consolidation groups (Laravel "ConsolidationGroup", "ConsolidationMember", "IntercompanyAccountMapping"
/// and the acquisition tables): the policies of a group, the consolidation methods and bases of a member, the intercompany mapping types,
/// the kinds of fair value adjustment and the synthetic account roles with their default codes.
/// </summary>
public static class ConsolidationVocabulary
{
    /// <summary>
    /// The difference of an elimination stays on the eliminated accounts.
    /// </summary>
    public const string KeepDifference = "keep_difference";

    /// <summary>
    /// The difference of an elimination is posted to the consolidation difference account.
    /// </summary>
    public const string PostToDifferenceAccount = "post_to_difference_account";

    /// <summary>
    /// The goodwill is not recognised.
    /// </summary>
    public const string GoodwillNone = "none";

    /// <summary>
    /// The goodwill is amortised on a straight line.
    /// </summary>
    public const string GoodwillStraightLine = "straight_line";

    /// <summary>
    /// The goodwill is only tested for impairment.
    /// </summary>
    public const string GoodwillImpairmentOnly = "impairment_only";

    /// <summary>
    /// The fair value adjustments of the first year are prorated.
    /// </summary>
    public const string ProRata = "pro_rata";

    /// <summary>
    /// The fair value adjustments of the first year count for the full year.
    /// </summary>
    public const string FullYear = "full_year";

    /// <summary>
    /// A negative goodwill goes to a consolidation reserve.
    /// </summary>
    public const string ConsolidationReserve = "consolidation_reserve";

    /// <summary>
    /// A negative goodwill is income of the year.
    /// </summary>
    public const string ImmediateIncome = "immediate_income";

    /// <summary>
    /// The goodwill is translated at the historical rate.
    /// </summary>
    public const string Historical = "historical";

    /// <summary>
    /// The goodwill is translated at the closing rate.
    /// </summary>
    public const string Closing = "closing";

    /// <summary>
    /// The member is fully consolidated.
    /// </summary>
    public const string MethodFull = "full";

    /// <summary>
    /// The member is consolidated in proportion to the ownership.
    /// </summary>
    public const string MethodProportional = "proportional";

    /// <summary>
    /// The member is carried at equity.
    /// </summary>
    public const string MethodEquity = "equity";

    /// <summary>
    /// The member is consolidated on its own fiscal year.
    /// </summary>
    public const string BasisOwnYear = "own_year";

    /// <summary>
    /// The member is consolidated on interim figures of twelve months.
    /// </summary>
    public const string BasisInterimTwelveMonths = "interim_twelve_months";

    /// <summary>
    /// The mapping pairs receivable and payable accounts.
    /// </summary>
    public const string MappingReceivablePayable = "receivable_payable";

    /// <summary>
    /// The mapping pairs revenue and cost accounts.
    /// </summary>
    public const string MappingRevenueCost = "revenue_cost";

    /// <summary>
    /// The mapping pairs investment and equity accounts.
    /// </summary>
    public const string MappingInvestmentEquity = "investment_equity";

    /// <summary>
    /// The fair value adjustment is on an asset.
    /// </summary>
    public const string AdjustmentAsset = "asset";

    /// <summary>
    /// The fair value adjustment is on a liability.
    /// </summary>
    public const string AdjustmentLiability = "liability";

    /// <summary>
    /// The role of the account that carries the goodwill.
    /// </summary>
    public const string RoleGoodwill = "goodwill";

    /// <summary>
    /// The role of the account that carries the goodwill amortisation.
    /// </summary>
    public const string RoleGoodwillAmortisation = "goodwill_amortisation";

    /// <summary>
    /// The role of the account that carries the goodwill impairment.
    /// </summary>
    public const string RoleGoodwillImpairment = "goodwill_impairment";

    /// <summary>
    /// The role of the account that carries the negative goodwill.
    /// </summary>
    public const string RoleNegativeGoodwill = "negative_goodwill";

    /// <summary>
    /// The role of the account that carries the minority interest in the equity.
    /// </summary>
    public const string RoleMinorityInterest = "minority_interest";

    /// <summary>
    /// The role of the account that carries the minority interest in the result.
    /// </summary>
    public const string RoleMinorityResult = "minority_result";

    /// <summary>
    /// The role of the account that carries the deferred taxes of the consolidation.
    /// </summary>
    public const string RoleDeferredTax = "deferred_tax";

    /// <summary>
    /// The role of the account that carries the eliminated unrealised profit.
    /// </summary>
    public const string RoleUnrealisedProfit = "unrealised_profit";

    /// <summary>
    /// The maximum length of a policy or a status value.
    /// </summary>
    public const int ValueMaxLength = 40;

    /// <summary>
    /// The consolidation run is complete and can still be removed.
    /// </summary>
    public const string StatusCompleted = "completed";

    /// <summary>
    /// The consolidation run is locked: it can no longer be removed.
    /// </summary>
    public const string StatusLocked = "locked";

    /// <summary>
    /// The adjustment eliminates intercompany receivables against payables.
    /// </summary>
    public const string AdjustmentIntercompanyBalance = "intercompany_balance";

    /// <summary>
    /// The adjustment eliminates intercompany revenue against cost.
    /// </summary>
    public const string AdjustmentIntercompanyRevenueCost = "intercompany_revenue_cost";

    /// <summary>
    /// The adjustment eliminates an investment against the equity of the member.
    /// </summary>
    public const string AdjustmentInvestmentEquity = "investment_equity";

    /// <summary>
    /// The adjustment carries a member at equity.
    /// </summary>
    public const string AdjustmentEquityMethod = "equity_method";

    /// <summary>
    /// The adjustment books the translation difference of a member.
    /// </summary>
    public const string AdjustmentTranslationDifference = "translation_difference";

    /// <summary>
    /// The adjustment recognises the goodwill of an acquisition.
    /// </summary>
    public const string AdjustmentGoodwill = "goodwill";

    /// <summary>
    /// The adjustment amortises or impairs the goodwill.
    /// </summary>
    public const string AdjustmentGoodwillAmortisation = "goodwill_amortisation";

    /// <summary>
    /// The adjustment eliminates the unrealised profit of an intragroup transaction.
    /// </summary>
    public const string AdjustmentUnrealisedProfit = "unrealised_profit";

    /// <summary>
    /// The adjustment eliminates an intragroup dividend.
    /// </summary>
    public const string AdjustmentDividend = "dividend";

    /// <summary>
    /// The adjustment releases a fair value adjustment.
    /// </summary>
    public const string AdjustmentFairValueRelease = "fair_value_release";

    /// <summary>
    /// The adjustment releases a provision of the acquisition.
    /// </summary>
    public const string AdjustmentProvisionRelease = "provision_release";

    /// <summary>
    /// The intragroup transaction is about inventory.
    /// </summary>
    public const string AssetInventory = "inventory";

    /// <summary>
    /// The intragroup transaction is about a fixed asset.
    /// </summary>
    public const string AssetFixed = "fixed_asset";

    /// <summary>
    /// The rate basis of a member that reports in the group currency.
    /// </summary>
    public const string RateNone = "none";

    /// <summary>
    /// The rate basis of the balance sheet accounts: the rate at the end of the period.
    /// </summary>
    public const string RateClosing = "closing";

    /// <summary>
    /// The rate basis of the income statement accounts: the average of the rates of the beginning of the year and the end of the period.
    /// </summary>
    public const string RateAverage = "average";

    /// <summary>
    /// The rate basis of the equity accounts when the group fixed a historical rate for the period.
    /// </summary>
    public const string RateHistorical = "historical";

    /// <summary>
    /// Gets the statuses of a consolidation run.
    /// </summary>
    public static IReadOnlyList<string> RunStatuses { get; } = [StatusCompleted, StatusLocked];

    /// <summary>
    /// Gets the types of a consolidation adjustment.
    /// </summary>
    public static IReadOnlyList<string> AdjustmentTypes { get; } =
    [
        AdjustmentIntercompanyBalance,
        AdjustmentIntercompanyRevenueCost,
        AdjustmentInvestmentEquity,
        AdjustmentEquityMethod,
        AdjustmentTranslationDifference,
        AdjustmentGoodwill,
        AdjustmentGoodwillAmortisation,
        AdjustmentUnrealisedProfit,
        AdjustmentDividend,
        AdjustmentFairValueRelease,
        AdjustmentProvisionRelease,
    ];

    /// <summary>
    /// Gets the kinds of asset an intragroup transaction is about.
    /// </summary>
    public static IReadOnlyList<string> AssetTypes { get; } = [AssetInventory, AssetFixed];

    /// <summary>
    /// Gets the policies of the elimination differences.
    /// </summary>
    public static IReadOnlyList<string> EliminationDifferencePolicies { get; } = [KeepDifference, PostToDifferenceAccount];

    /// <summary>
    /// Gets the goodwill methods.
    /// </summary>
    public static IReadOnlyList<string> GoodwillMethods { get; } = [GoodwillNone, GoodwillStraightLine, GoodwillImpairmentOnly];

    /// <summary>
    /// Gets the rules of the fair value adjustments of the first year.
    /// </summary>
    public static IReadOnlyList<string> FairValueFirstYearRules { get; } = [ProRata, FullYear];

    /// <summary>
    /// Gets the treatments of a negative goodwill.
    /// </summary>
    public static IReadOnlyList<string> NegativeGoodwillTreatments { get; } = [ConsolidationReserve, ImmediateIncome];

    /// <summary>
    /// Gets the translations of the goodwill.
    /// </summary>
    public static IReadOnlyList<string> GoodwillTranslations { get; } = [Historical, Closing];

    /// <summary>
    /// Gets the consolidation methods of a member.
    /// </summary>
    public static IReadOnlyList<string> ConsolidationMethods { get; } = [MethodFull, MethodProportional, MethodEquity];

    /// <summary>
    /// Gets the consolidation bases of a member.
    /// </summary>
    public static IReadOnlyList<string> ConsolidationBases { get; } = [BasisOwnYear, BasisInterimTwelveMonths];

    /// <summary>
    /// Gets the types of an intercompany account mapping.
    /// </summary>
    public static IReadOnlyList<string> MappingTypes { get; } = [MappingReceivablePayable, MappingRevenueCost, MappingInvestmentEquity];

    /// <summary>
    /// Gets the kinds of account a fair value adjustment is on.
    /// </summary>
    public static IReadOnlyList<string> AdjustmentAccountTypes { get; } = [AdjustmentAsset, AdjustmentLiability];

    /// <summary>
    /// Gets the default code of each synthetic account role of a group.
    /// </summary>
    public static IReadOnlyDictionary<string, string> SyntheticDefaults { get; } = new Dictionary<string, string>(StringComparer.Ordinal)
    {
        [RoleGoodwill] = "CONS-GW",
        [RoleGoodwillAmortisation] = "CONS-GW-AMORT",
        [RoleGoodwillImpairment] = "CONS-GW-IMP",
        [RoleNegativeGoodwill] = "CONS-NEG-GW",
        [RoleMinorityInterest] = "CONS-MINORITY",
        [RoleMinorityResult] = "CONS-MINORITY-PL",
        [RoleDeferredTax] = "CONS-DTA",
        [RoleUnrealisedProfit] = "CONS-UPR",
    };

    /// <summary>
    /// Tells whether a value belongs to a vocabulary.
    /// </summary>
    /// <param name="vocabulary">The vocabulary.</param>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when the value is one of the words of the vocabulary.</returns>
    public static bool Has(IReadOnlyList<string> vocabulary, string? value)
    {
        ArgumentNullException.ThrowIfNull(vocabulary);
        return value is not null && vocabulary.Contains(value, StringComparer.Ordinal);
    }

    /// <summary>
    /// Returns a value that belongs to a vocabulary.
    /// </summary>
    /// <param name="vocabulary">The vocabulary.</param>
    /// <param name="value">The value.</param>
    /// <param name="parameterName">The name of the parameter that carries the value.</param>
    /// <returns>The same word, once it is known to be allowed.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The value is not one of the words of the vocabulary.</exception>
    public static string Require(IReadOnlyList<string> vocabulary, string? value, string parameterName) =>
        Has(vocabulary, value) ? value! : throw new ArgumentOutOfRangeException(parameterName, value, "The value is not allowed.");
}
