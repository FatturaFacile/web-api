// <copyright file="FatturaPaLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// A line ("DettaglioLinee") of a received document.
/// </summary>
/// <param name="LineNumber">The line number.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity, or <see langword="null"/>.</param>
/// <param name="UnitOfMeasure">The unit of measure, or <see langword="null"/>.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="LineTotal">The taxable total of the line.</param>
/// <param name="TaxRate">The VAT rate percentage.</param>
/// <param name="VatNature">The VAT nature code, or <see langword="null"/>.</param>
/// <param name="CompetenceStart">The start of the competence period, or <see langword="null"/>.</param>
/// <param name="CompetenceEnd">The end of the competence period, or <see langword="null"/>.</param>
public sealed record FatturaPaLine(
    int LineNumber,
    string Description,
    decimal? Quantity,
    string? UnitOfMeasure,
    decimal UnitPrice,
    decimal LineTotal,
    decimal TaxRate,
    string? VatNature,
    DateOnly? CompetenceStart,
    DateOnly? CompetenceEnd);
