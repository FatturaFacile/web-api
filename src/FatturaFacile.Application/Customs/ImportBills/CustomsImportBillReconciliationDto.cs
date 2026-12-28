// <copyright file="CustomsImportBillReconciliationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.ImportBills;

/// <summary>A bill against the invoice of the customs broker.</summary>
/// <param name="BillTotal">Duty plus import VAT of the bill.</param>
/// <param name="SupplierTotal">The total of the broker invoice; none without an invoice.</param>
/// <param name="Remainder">What the broker charged beyond the bill, its own fee.</param>
/// <param name="Matches">Whether the two totals are equal.</param>
public sealed record CustomsImportBillReconciliationDto(decimal BillTotal, decimal? SupplierTotal, decimal? Remainder, bool Matches);
