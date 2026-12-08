// <copyright file="ItalianVatVentilationContent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ItalianVat;

/// <summary>
/// What a ventilation of the takings records.
/// </summary>
/// <param name="GrossTakings">The takings of the day, VAT included.</param>
/// <param name="PurchaseBasisJson">The purchases by rate used as the split key, as JSON.</param>
/// <param name="BreakdownJson">The split by rate, as JSON.</param>
/// <param name="TotalTaxable">The total taxable amount.</param>
/// <param name="TotalVat">The total VAT.</param>
public sealed record ItalianVatVentilationContent(
    decimal GrossTakings,
    string PurchaseBasisJson,
    string BreakdownJson,
    decimal TotalTaxable,
    decimal TotalVat);
