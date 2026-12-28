// <copyright file="VatBreakdownRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>The totals of one VAT rate and nature.</summary>
/// <param name="Rate">The rate.</param>
/// <param name="Nature">The nature.</param>
/// <param name="Department">The RT department, where departments apply.</param>
/// <param name="Net">The net.</param>
/// <param name="Vat">The VAT.</param>
/// <param name="Gross">The gross.</param>
public sealed record VatBreakdownRow(decimal Rate, string? Nature, int? Department, decimal Net, decimal Vat, decimal Gross);
