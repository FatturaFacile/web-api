// <copyright file="ProcurementSettingsChange.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The changes of an update of the procurement settings: a <see langword="null"/> member is not changed.
/// </summary>
public sealed record ProcurementSettingsChange
{
    /// <summary>
    /// Gets the over-receipt tolerance in percent.
    /// </summary>
    public decimal? OverReceiptTolerancePercent { get; init; }

    /// <summary>
    /// Gets the under-receipt tolerance in percent.
    /// </summary>
    public decimal? UnderReceiptTolerancePercent { get; init; }

    /// <summary>
    /// Gets the invoice price tolerance in percent.
    /// </summary>
    public decimal? PriceTolerancePercent { get; init; }

    /// <summary>
    /// Gets the invoice price tolerance as an amount.
    /// </summary>
    public decimal? PriceToleranceAmount { get; init; }

    /// <summary>
    /// Gets a value indicating whether a mismatching supplier invoice is blocked for payment.
    /// </summary>
    public bool? BlockInvoiceOnMismatch { get; init; }

    /// <summary>
    /// Gets the code of the clearing account of the landed costs.
    /// </summary>
    public string? LandedCostClearingAccountCode { get; init; }

    /// <summary>
    /// Gets the budget enforcement policy ("warning" or "hard_block").
    /// </summary>
    public string? BudgetEnforcementPolicy { get; init; }

    /// <summary>
    /// Gets a value indicating whether purchase suggestions are generated automatically.
    /// </summary>
    public bool? AutoGeneratePurchaseSuggestions { get; init; }

    /// <summary>
    /// Gets a value indicating whether the suggestions are converted to draft purchase orders automatically.
    /// </summary>
    public bool? AutoConvertSuggestionsToDraftPo { get; init; }

    /// <summary>
    /// Gets a value indicating whether the demand forecast feeds the suggestions.
    /// </summary>
    public bool? UseForecastDemand { get; init; }

    /// <summary>
    /// Gets the extra cover days added to the forecast demand.
    /// </summary>
    public int? ForecastExtraCoverDays { get; init; }

    /// <summary>
    /// Gets the quality score points taken off by a minor non-conformance.
    /// </summary>
    public int? NcrPenaltyMinor { get; init; }

    /// <summary>
    /// Gets the quality score points taken off by a major non-conformance.
    /// </summary>
    public int? NcrPenaltyMajor { get; init; }

    /// <summary>
    /// Gets the quality score points taken off by a critical non-conformance.
    /// </summary>
    public int? NcrPenaltyCritical { get; init; }
}
