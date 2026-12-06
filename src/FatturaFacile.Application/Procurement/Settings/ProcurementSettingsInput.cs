// <copyright file="ProcurementSettingsInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Settings;

/// <summary>
/// The body of the update of the procurement settings as the client sent it (Laravel "UpdateProcurementSettingsRequest"): an
/// absent field stays absent, so only the fields that were sent change.
/// </summary>
public sealed record ProcurementSettingsInput
{
    /// <summary>
    /// Gets the over-receipt tolerance in percent.
    /// </summary>
    public Optional<decimal?> OverReceiptTolerancePercent { get; init; }

    /// <summary>
    /// Gets the under-receipt tolerance in percent.
    /// </summary>
    public Optional<decimal?> UnderReceiptTolerancePercent { get; init; }

    /// <summary>
    /// Gets the invoice price tolerance in percent.
    /// </summary>
    public Optional<decimal?> PriceTolerancePercent { get; init; }

    /// <summary>
    /// Gets the invoice price tolerance as an amount.
    /// </summary>
    public Optional<decimal?> PriceToleranceAmount { get; init; }

    /// <summary>
    /// Gets a value indicating whether a mismatching supplier invoice is blocked for payment.
    /// </summary>
    public Optional<bool?> BlockInvoiceOnMismatch { get; init; }

    /// <summary>
    /// Gets the code of the clearing account of the landed costs.
    /// </summary>
    public Optional<string?> LandedCostClearingAccountCode { get; init; }

    /// <summary>
    /// Gets the budget enforcement policy.
    /// </summary>
    public Optional<string?> BudgetEnforcementPolicy { get; init; }

    /// <summary>
    /// Gets a value indicating whether purchase suggestions are generated automatically.
    /// </summary>
    public Optional<bool?> AutoGeneratePurchaseSuggestions { get; init; }

    /// <summary>
    /// Gets a value indicating whether suggestions become draft purchase orders automatically.
    /// </summary>
    public Optional<bool?> AutoConvertSuggestionsToDraftPo { get; init; }

    /// <summary>
    /// Gets a value indicating whether the demand forecast feeds the suggestions.
    /// </summary>
    public Optional<bool?> UseForecastDemand { get; init; }

    /// <summary>
    /// Gets the extra cover days of the forecast demand.
    /// </summary>
    public Optional<int?> ForecastExtraCoverDays { get; init; }

    /// <summary>
    /// Gets the quality points a minor non-conformance costs.
    /// </summary>
    public Optional<int?> NcrPenaltyMinor { get; init; }

    /// <summary>
    /// Gets the quality points a major non-conformance costs.
    /// </summary>
    public Optional<int?> NcrPenaltyMajor { get; init; }

    /// <summary>
    /// Gets the quality points a critical non-conformance costs.
    /// </summary>
    public Optional<int?> NcrPenaltyCritical { get; init; }
}
