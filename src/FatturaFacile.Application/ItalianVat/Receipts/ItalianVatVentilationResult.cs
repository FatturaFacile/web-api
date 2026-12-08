// <copyright file="ItalianVatVentilationResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.ItalianVat.Receipts;

/// <summary>
/// The split of the takings by rate.
/// </summary>
/// <param name="Lines">The parts, in the order of the purchase basis.</param>
/// <param name="TotalTaxable">The total taxable amount.</param>
/// <param name="TotalVat">The total VAT.</param>
public sealed record ItalianVatVentilationResult(
    IReadOnlyList<ItalianVatVentilationLine> Lines,
    [property: FixedScaleDecimal(2)] decimal TotalTaxable,
    [property: FixedScaleDecimal(2)] decimal TotalVat);
