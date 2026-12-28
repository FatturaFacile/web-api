// <copyright file="ZClosureCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalPrinters;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Adds up the documents of an open day; a sale adds, a void or a return subtracts.</summary>
public static class ZClosureCalculator
{
    /// <summary>Totals the documents.</summary>
    /// <param name="emissions">The documents the device accepted.</param>
    /// <param name="zReportNumber">The closure number.</param>
    /// <returns>The totals.</returns>
    public static ZReportTotals Totals(IReadOnlyList<FiscalReceiptEmission> emissions, int zReportNumber)
    {
        ArgumentNullException.ThrowIfNull(emissions);
        var rows = emissions
            .SelectMany(e => (FiscalJson.Read<List<VatBreakdownRow>>(e.VatBreakdownJson) ?? []).Select(r => (Sign: SignOf(e), Row: r)))
            .GroupBy(x => (x.Row.Rate, x.Row.Nature))
            .Select(g => new VatBreakdownRow(
                g.Key.Rate,
                g.Key.Nature,
                g.First().Row.Department,
                g.Sum(x => x.Sign * x.Row.Net),
                g.Sum(x => x.Sign * x.Row.Vat),
                g.Sum(x => x.Sign * x.Row.Gross)))
            .OrderByDescending(r => r.Rate)
            .ThenBy(r => r.Nature, StringComparer.Ordinal)
            .ToList();
        return new ZReportTotals(
            zReportNumber,
            Count(emissions, FiscalDocumentTypes.SaleReceipt),
            Count(emissions, FiscalDocumentTypes.VoidReceipt),
            Count(emissions, FiscalDocumentTypes.ReturnReceipt),
            emissions.Sum(e => SignOf(e) * e.CashAmount),
            emissions.Sum(e => SignOf(e) * e.ElectronicAmount),
            emissions.Sum(e => SignOf(e) * e.TotalAmount),
            rows);
    }

    private static decimal SignOf(FiscalReceiptEmission emission) =>
        string.Equals(emission.DocumentType, FiscalDocumentTypes.SaleReceipt, StringComparison.Ordinal) ? 1m : -1m;

    private static int Count(IReadOnlyList<FiscalReceiptEmission> emissions, string type) =>
        emissions.Count(e => string.Equals(e.DocumentType, type, StringComparison.Ordinal));
}
