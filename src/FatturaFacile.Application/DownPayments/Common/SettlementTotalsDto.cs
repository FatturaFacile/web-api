// <copyright file="SettlementTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// The totals of a final settlement invoice: the supply, what the advances take back and what remains to pay.
/// </summary>
/// <param name="SupplyNet">The net of the supply.</param>
/// <param name="SupplyVat">The VAT of the supply.</param>
/// <param name="SupplyGross">The gross of the supply.</param>
/// <param name="DeductedNet">The net the advances take back.</param>
/// <param name="DeductedVat">The VAT the advances take back.</param>
/// <param name="DeductedGross">The gross the advances take back.</param>
/// <param name="FinalNet">The net of the final invoice.</param>
/// <param name="FinalVat">The VAT of the final invoice.</param>
/// <param name="FinalGross">The gross of the final invoice.</param>
/// <param name="VatRoundingDifference">The cents of VAT the rounding of the lines moves between supply, deductions and final invoice.</param>
public sealed record SettlementTotalsDto(
    [property: FixedScaleDecimal(2)] decimal SupplyNet,
    [property: FixedScaleDecimal(2)] decimal SupplyVat,
    [property: FixedScaleDecimal(2)] decimal SupplyGross,
    [property: FixedScaleDecimal(2)] decimal DeductedNet,
    [property: FixedScaleDecimal(2)] decimal DeductedVat,
    [property: FixedScaleDecimal(2)] decimal DeductedGross,
    [property: FixedScaleDecimal(2)] decimal FinalNet,
    [property: FixedScaleDecimal(2)] decimal FinalVat,
    [property: FixedScaleDecimal(2)] decimal FinalGross,
    [property: FixedScaleDecimal(2)] decimal VatRoundingDifference);
