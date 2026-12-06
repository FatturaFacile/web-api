// <copyright file="ProcurementSettingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Procurement.Settings;

/// <summary>
/// The procurement settings of the tenant as the API returns them (Laravel "present").
/// </summary>
/// <param name="OverReceiptTolerancePercent">The over-receipt tolerance in percent, with two decimals.</param>
/// <param name="UnderReceiptTolerancePercent">The under-receipt tolerance in percent, with two decimals.</param>
/// <param name="PriceTolerancePercent">The invoice price tolerance in percent, with two decimals.</param>
/// <param name="PriceToleranceAmount">The invoice price tolerance as an amount, with two decimals.</param>
/// <param name="BlockInvoiceOnMismatch">Whether a mismatching supplier invoice is blocked for payment.</param>
/// <param name="LandedCostClearingAccountCode">The clearing account of the landed costs.</param>
/// <param name="BudgetEnforcementPolicy">The budget policy ("warning" or "hard_block").</param>
/// <param name="AutoGeneratePurchaseSuggestions">Whether purchase suggestions are generated automatically.</param>
/// <param name="AutoConvertSuggestionsToDraftPo">Whether suggestions become draft purchase orders automatically.</param>
/// <param name="UseForecastDemand">Whether the demand forecast feeds the suggestions.</param>
/// <param name="ForecastExtraCoverDays">The extra cover days of the forecast demand.</param>
/// <param name="NcrPenaltyMinor">The quality points a minor non-conformance costs.</param>
/// <param name="NcrPenaltyMajor">The quality points a major non-conformance costs.</param>
/// <param name="NcrPenaltyCritical">The quality points a critical non-conformance costs.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel settings field by field.")]
public sealed record ProcurementSettingsDto(
    string OverReceiptTolerancePercent,
    string UnderReceiptTolerancePercent,
    string PriceTolerancePercent,
    string PriceToleranceAmount,
    bool BlockInvoiceOnMismatch,
    string LandedCostClearingAccountCode,
    string BudgetEnforcementPolicy,
    bool AutoGeneratePurchaseSuggestions,
    bool AutoConvertSuggestionsToDraftPo,
    bool UseForecastDemand,
    int ForecastExtraCoverDays,
    int NcrPenaltyMinor,
    int NcrPenaltyMajor,
    int NcrPenaltyCritical);
