// <copyright file="ProcurementSettingsPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.Settings;

/// <summary>
/// Maps the procurement settings to the response contract.
/// </summary>
public static class ProcurementSettingsPresenter
{
    /// <summary>
    /// Maps the settings.
    /// </summary>
    /// <param name="settings">The settings.</param>
    /// <returns>The response record.</returns>
    public static ProcurementSettingsDto Map(ProcurementSetting settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return new ProcurementSettingsDto(
            ProcurementDecimal.Text(settings.OverReceiptTolerancePercent),
            ProcurementDecimal.Text(settings.UnderReceiptTolerancePercent),
            ProcurementDecimal.Text(settings.PriceTolerancePercent),
            ProcurementDecimal.Text(settings.PriceToleranceAmount),
            settings.BlockInvoiceOnMismatch,
            settings.LandedCostClearingAccountCode,
            settings.BudgetEnforcementPolicy,
            settings.AutoGeneratePurchaseSuggestions,
            settings.AutoConvertSuggestionsToDraftPo,
            settings.UseForecastDemand,
            settings.ForecastExtraCoverDays,
            settings.NcrPenaltyMinor,
            settings.NcrPenaltyMajor,
            settings.NcrPenaltyCritical);
    }
}
