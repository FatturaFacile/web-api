// <copyright file="AdvanceRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// What one advance installment asks for, split over the VAT rates still open.
/// </summary>
/// <param name="AmountNet">The net.</param>
/// <param name="AmountVat">The VAT.</param>
/// <param name="AmountGross">The gross.</param>
/// <param name="VatBreakdown">The slices by rate.</param>
/// <param name="RoundingDrift">What the slices miss of a requested gross.</param>
public sealed record AdvanceRow(
    [property: FixedScaleDecimal(2)] decimal AmountNet,
    [property: FixedScaleDecimal(2)] decimal AmountVat,
    [property: FixedScaleDecimal(2)] decimal AmountGross,
    IReadOnlyList<VatSlice> VatBreakdown,
    [property: FixedScaleDecimal(2)] decimal RoundingDrift);
