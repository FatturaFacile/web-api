// <copyright file="ItalianVatVentilationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.ItalianVat.Receipts;

/// <summary>
/// A registered ventilation (Laravel "VatVentilationResource").
/// </summary>
/// <param name="Id">The ventilation.</param>
/// <param name="EntryDate">The day of the takings.</param>
/// <param name="GrossTakings">The takings.</param>
/// <param name="PurchaseBasis">The purchases by rate.</param>
/// <param name="Breakdown">The split by rate.</param>
/// <param name="TotalTaxable">The total taxable amount.</param>
/// <param name="TotalVat">The total VAT.</param>
/// <param name="RegisteredAt">The registration time (ISO 8601).</param>
public sealed record ItalianVatVentilationDto(
    Guid Id,
    DateOnly EntryDate,
    [property: FixedScaleDecimal(2)] decimal GrossTakings,
    IReadOnlyList<ItalianVatPurchaseBasisLine> PurchaseBasis,
    IReadOnlyList<ItalianVatVentilationLine> Breakdown,
    [property: FixedScaleDecimal(2)] decimal TotalTaxable,
    [property: FixedScaleDecimal(2)] decimal TotalVat,
    string RegisteredAt);
