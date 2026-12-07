// <copyright file="SwissVatAdjustmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.Application.SwissVat.Adjustments;

/// <summary>
/// An input tax adjustment of the Swiss VAT return (Laravel "InputTaxAdjustmentResource"); the amounts and rates are texts with two
/// decimals.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="SwissVatReturnId">The return the adjustment is reported in, if any.</param>
/// <param name="AdjustmentType">The adjustment type.</param>
/// <param name="AfcBox">The box of the VAT form.</param>
/// <param name="EffectiveDate">The day the adjustment takes effect.</param>
/// <param name="FiscalYear">The fiscal year.</param>
/// <param name="AssetCategory">The asset category.</param>
/// <param name="Description">The description.</param>
/// <param name="ReferenceDocument">The reference document.</param>
/// <param name="OriginalCostChf">The original cost.</param>
/// <param name="OriginalVatRate">The VAT rate of the original purchase.</param>
/// <param name="YearsElapsed">The years elapsed since the purchase.</param>
/// <param name="PrivateOrExemptRatio">The share of private or exempt use.</param>
/// <param name="AdjustmentAmountChf">The adjustment of the input tax.</param>
/// <param name="LegalBasis">The legal basis.</param>
/// <param name="Status">The status ("draft" or "approved").</param>
/// <param name="Notes">The notes.</param>
public sealed record SwissVatAdjustmentDto(
    Guid Id,
    Guid? SwissVatReturnId,
    string AdjustmentType,
    string AfcBox,
    string EffectiveDate,
    int FiscalYear,
    string? AssetCategory,
    string Description,
    string? ReferenceDocument,
    string? OriginalCostChf,
    string? OriginalVatRate,
    int? YearsElapsed,
    string? PrivateOrExemptRatio,
    string AdjustmentAmountChf,
    string LegalBasis,
    string Status,
    string? Notes)
{
    /// <summary>
    /// Builds the response of an adjustment.
    /// </summary>
    /// <param name="adjustment">The adjustment.</param>
    /// <returns>The response.</returns>
    public static SwissVatAdjustmentDto From(SwissVatInputTaxAdjustment adjustment)
    {
        ArgumentNullException.ThrowIfNull(adjustment);
        return new SwissVatAdjustmentDto(
            adjustment.Id,
            adjustment.SwissVatReturnId,
            adjustment.AdjustmentType,
            adjustment.AfcBox,
            LedgerDateFormat.Day(adjustment.EffectiveDate),
            adjustment.FiscalYear,
            adjustment.AssetCategory,
            adjustment.Description,
            adjustment.ReferenceDocument,
            adjustment.OriginalCostChf is { } cost ? VatSettlementDto.Two(cost) : null,
            adjustment.OriginalVatRate is { } rate ? VatSettlementDto.Two(rate) : null,
            adjustment.YearsElapsed,
            adjustment.PrivateOrExemptRatio is { } ratio ? VatSettlementDto.Two(ratio) : null,
            VatSettlementDto.Two(adjustment.AdjustmentAmountChf),
            adjustment.LegalBasis,
            adjustment.Status,
            adjustment.Notes);
    }
}
