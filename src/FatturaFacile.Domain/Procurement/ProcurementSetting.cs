// <copyright file="ProcurementSetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The procurement settings of a tenant (table "procurement_settings", one row per tenant): the receipt and invoice tolerances
/// of the three-way match, the landed cost clearing account, the budget policy, the purchase suggestion switches and the
/// non-conformance penalties of the supplier rating.
/// </summary>
public sealed class ProcurementSetting : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The budget policy that only warns about an exceeded budget (the default).
    /// </summary>
    public const string WarningPolicy = "warning";

    /// <summary>
    /// The budget policy that refuses a document that exceeds the budget.
    /// </summary>
    public const string HardBlockPolicy = "hard_block";

    /// <summary>
    /// The maximum length of the clearing account code.
    /// </summary>
    public const int AccountCodeMaxLength = 20;

    /// <summary>
    /// The default clearing account of the landed costs.
    /// </summary>
    public const string DefaultClearingAccount = "2015";

    /// <summary>
    /// The highest tolerance and penalty percentage.
    /// </summary>
    public const int MaxPercent = 100;

    /// <summary>
    /// The highest number of extra forecast cover days.
    /// </summary>
    public const int MaxCoverDays = 365;

    private static readonly string[] Policies = [WarningPolicy, HardBlockPolicy];

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the over-receipt tolerance in percent.
    /// </summary>
    public decimal OverReceiptTolerancePercent { get; private set; }

    /// <summary>
    /// Gets the under-receipt tolerance in percent.
    /// </summary>
    public decimal UnderReceiptTolerancePercent { get; private set; }

    /// <summary>
    /// Gets the invoice price tolerance in percent.
    /// </summary>
    public decimal PriceTolerancePercent { get; private set; }

    /// <summary>
    /// Gets the invoice price tolerance as an amount.
    /// </summary>
    public decimal PriceToleranceAmount { get; private set; }

    /// <summary>
    /// Gets a value indicating whether a mismatching supplier invoice is blocked for payment.
    /// </summary>
    public bool BlockInvoiceOnMismatch { get; private set; } = true;

    /// <summary>
    /// Gets the code of the clearing account of the landed costs.
    /// </summary>
    public string LandedCostClearingAccountCode { get; private set; } = DefaultClearingAccount;

    /// <summary>
    /// Gets the budget enforcement policy.
    /// </summary>
    public string BudgetEnforcementPolicy { get; private set; } = WarningPolicy;

    /// <summary>
    /// Gets a value indicating whether purchase suggestions are generated automatically.
    /// </summary>
    public bool AutoGeneratePurchaseSuggestions { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the suggestions are converted to draft purchase orders automatically.
    /// </summary>
    public bool AutoConvertSuggestionsToDraftPo { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the demand forecast feeds the suggestions.
    /// </summary>
    public bool UseForecastDemand { get; private set; } = true;

    /// <summary>
    /// Gets the extra cover days added to the forecast demand.
    /// </summary>
    public int ForecastExtraCoverDays { get; private set; }

    /// <summary>
    /// Gets the score points a minor non-conformance takes off the supplier quality.
    /// </summary>
    public int NcrPenaltyMinor { get; private set; } = 2;

    /// <summary>
    /// Gets the score points a major non-conformance takes off the supplier quality.
    /// </summary>
    public int NcrPenaltyMajor { get; private set; } = 5;

    /// <summary>
    /// Gets the score points a critical non-conformance takes off the supplier quality.
    /// </summary>
    public int NcrPenaltyCritical { get; private set; } = 15;

    /// <summary>
    /// Determines whether a value is a budget enforcement policy.
    /// </summary>
    /// <param name="policy">The value.</param>
    /// <returns><see langword="true"/> for "warning" and "hard_block".</returns>
    public static bool IsValidPolicy(string? policy) => policy is not null && Policies.Contains(policy, StringComparer.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Applies the members of a change that are set.
    /// </summary>
    /// <param name="change">The change.</param>
    /// <exception cref="ArgumentOutOfRangeException">A figure or the policy is outside its range.</exception>
    public void Apply(ProcurementSettingsChange change)
    {
        ArgumentNullException.ThrowIfNull(change);
        OverReceiptTolerancePercent = Percent(change.OverReceiptTolerancePercent, OverReceiptTolerancePercent, nameof(change.OverReceiptTolerancePercent));
        UnderReceiptTolerancePercent = Percent(change.UnderReceiptTolerancePercent, UnderReceiptTolerancePercent, nameof(change.UnderReceiptTolerancePercent));
        PriceTolerancePercent = Percent(change.PriceTolerancePercent, PriceTolerancePercent, nameof(change.PriceTolerancePercent));
        PriceToleranceAmount = Money(change.PriceToleranceAmount, PriceToleranceAmount, nameof(change.PriceToleranceAmount));
        BlockInvoiceOnMismatch = change.BlockInvoiceOnMismatch ?? BlockInvoiceOnMismatch;
        LandedCostClearingAccountCode = change.LandedCostClearingAccountCode is null
            ? LandedCostClearingAccountCode
            : CatalogText.Required(change.LandedCostClearingAccountCode, AccountCodeMaxLength, nameof(change.LandedCostClearingAccountCode));
        BudgetEnforcementPolicy = change.BudgetEnforcementPolicy is null
            ? BudgetEnforcementPolicy
            : Policy(change.BudgetEnforcementPolicy);
        AutoGeneratePurchaseSuggestions = change.AutoGeneratePurchaseSuggestions ?? AutoGeneratePurchaseSuggestions;
        AutoConvertSuggestionsToDraftPo = change.AutoConvertSuggestionsToDraftPo ?? AutoConvertSuggestionsToDraftPo;
        UseForecastDemand = change.UseForecastDemand ?? UseForecastDemand;
        ForecastExtraCoverDays = Points(change.ForecastExtraCoverDays, ForecastExtraCoverDays, MaxCoverDays, nameof(change.ForecastExtraCoverDays));
        NcrPenaltyMinor = Points(change.NcrPenaltyMinor, NcrPenaltyMinor, MaxPercent, nameof(change.NcrPenaltyMinor));
        NcrPenaltyMajor = Points(change.NcrPenaltyMajor, NcrPenaltyMajor, MaxPercent, nameof(change.NcrPenaltyMajor));
        NcrPenaltyCritical = Points(change.NcrPenaltyCritical, NcrPenaltyCritical, MaxPercent, nameof(change.NcrPenaltyCritical));
    }

    private static decimal Percent(decimal? value, decimal current, string name) => value switch
    {
        null => current,
        >= 0m and <= 100m => decimal.Round(value.Value, 2, MidpointRounding.AwayFromZero),
        _ => throw new ArgumentOutOfRangeException(name, value, "The percentage must be between 0 and 100."),
    };

    private static decimal Money(decimal? value, decimal current, string name) => value switch
    {
        null => current,
        >= 0m => decimal.Round(value.Value, 2, MidpointRounding.AwayFromZero),
        _ => throw new ArgumentOutOfRangeException(name, value, "The amount cannot be negative."),
    };

    private static int Points(int? value, int current, int max, string name) => value switch
    {
        null => current,
        >= 0 when value <= max => value.Value,
        _ => throw new ArgumentOutOfRangeException(name, value, "The value is outside its range."),
    };

    private static string Policy(string value) =>
        IsValidPolicy(value) ? value : throw new ArgumentOutOfRangeException(nameof(value), value, "Unknown budget enforcement policy.");
}
