// <copyright file="VatCalculationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.VatCalculator;

/// <summary>The result of a VAT calculation.</summary>
/// <param name="Currency">The currency of the country.</param>
/// <param name="Rows">The figures of each amount.</param>
/// <param name="Groups">The totals by rate, highest rate first.</param>
/// <param name="Subtotal">The total taxable amount.</param>
/// <param name="VatTotal">The total VAT.</param>
/// <param name="Rounding">The 0.05 rounding difference (0 when not applied).</param>
/// <param name="Total">The total including VAT and rounding.</param>
public sealed record VatCalculationDto(
    string Currency,
    IReadOnlyList<VatRowDto> Rows,
    IReadOnlyList<VatGroupDto> Groups,
    decimal Subtotal,
    decimal VatTotal,
    decimal Rounding,
    decimal Total);
