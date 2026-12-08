// <copyright file="TaxReportCsvWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// The CSV files of the tax reports, written like PHP "fputcsv": comma separated, quoted when needed, LF line ends.
/// </summary>
public static class TaxReportCsvWriter
{
    private static readonly char[] Special = [',', '"', '\r', '\n', '\t', ' '];

    /// <summary>Writes the stamp duty report: one row per invoice, then the total.</summary>
    /// <param name="report">The report.</param>
    /// <returns>The UTF-8 bytes.</returns>
    public static byte[] Write(StampDutyReportDto report)
    {
        ArgumentNullException.ThrowIfNull(report);
        var csv = new StringBuilder();
        Row(csv, "invoice_number", "date", "customer", "amount");
        foreach (var row in report.Invoices)
        {
            Row(csv, row.Number, Day(row.Date), row.Customer, Amount(row.Amount));
        }

        Row(csv, "TOTAL", string.Empty, $"F24 {report.F24.Tributo} due {Day(report.F24.DueDate)}", Amount(report.TotalAmount));
        return Encoding.UTF8.GetBytes(csv.ToString());
    }

    /// <summary>Writes the withholding report: one row per supplier and reason, then the totals.</summary>
    /// <param name="report">The report.</param>
    /// <returns>The UTF-8 bytes.</returns>
    public static byte[] Write(TaxWithholdingReportDto report)
    {
        ArgumentNullException.ThrowIfNull(report);
        var csv = new StringBuilder();
        Row(csv, "supplier", "fiscal_code", "vat_number", "reason", "invoices", "gross_paid", "taxable", "withheld");
        foreach (var row in report.Suppliers)
        {
            Row(
                csv,
                row.Name,
                row.FiscalCode ?? string.Empty,
                row.VatNumber ?? string.Empty,
                row.Reason ?? string.Empty,
                row.Invoices.ToString(CultureInfo.InvariantCulture),
                Amount(row.GrossPaid),
                Amount(row.Taxable),
                Amount(row.Withheld));
        }

        var totals = report.Totals;
        Row(csv, "TOTAL", string.Empty, string.Empty, string.Empty, string.Empty, Amount(totals.GrossPaid), Amount(totals.Taxable), Amount(totals.Withheld));
        return Encoding.UTF8.GetBytes(csv.ToString());
    }

    private static string Amount(decimal value) => value.ToString("F2", CultureInfo.InvariantCulture);

    private static string Day(DateOnly value) => value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static void Row(StringBuilder csv, params string[] values) =>
        _ = csv.AppendJoin(',', values.Select(Quote)).Append('\n');

    private static string Quote(string value) => value.IndexOfAny(Special) < 0
        ? value
        : "\"" + value.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";
}
