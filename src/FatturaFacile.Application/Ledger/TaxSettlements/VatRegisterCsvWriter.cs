// <copyright file="VatRegisterCsvWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Ledger.Export;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Writes a VAT register as a CSV file (Laravel "TaxSettlementExportService::registerCsv"): a header, a row per line and a totals row.
/// </summary>
public static class VatRegisterCsvWriter
{
    /// <summary>
    /// Writes a register.
    /// </summary>
    /// <param name="type">The register type.</param>
    /// <param name="register">The register.</param>
    /// <param name="first">The first day of the register.</param>
    /// <param name="last">The last day of the register.</param>
    /// <returns>The CSV file.</returns>
    public static LedgerExportFile Write(string type, VatRegisterDto register, DateOnly first, DateOnly last)
    {
        ArgumentNullException.ThrowIfNull(type);
        ArgumentNullException.ThrowIfNull(register);
        StringBuilder text = new();
        _ = text.Append("date,entry_number,account,description,vat_rate,taxable_amount,vat_amount\r\n");
        foreach (var line in register.Lines)
        {
            _ = text
                .Append(line.PostingDate).Append(',')
                .Append(Quote(line.EntryNumber)).Append(',')
                .Append(Quote(line.AccountCode)).Append(',')
                .Append(Quote(line.Description)).Append(',')
                .Append(line.VatRate?.ToString("0.00", CultureInfo.InvariantCulture)).Append(',')
                .Append(line.TaxableAmount.ToString("0.00", CultureInfo.InvariantCulture)).Append(',')
                .Append(line.VatAmount.ToString("0.00", CultureInfo.InvariantCulture)).Append("\r\n");
        }

        _ = text
            .Append("total,,,,,")
            .Append(register.Totals.TaxableAmount.ToString("0.00", CultureInfo.InvariantCulture)).Append(',')
            .Append(register.Totals.VatAmount.ToString("0.00", CultureInfo.InvariantCulture)).Append("\r\n");
        var name = $"vat-register-{type}-{LedgerDateFormat.Day(first)}-{LedgerDateFormat.Day(last)}.csv";
        return new LedgerExportFile(Encoding.UTF8.GetBytes(text.ToString()), "text/csv", name);
    }

    private static string Quote(string value) => "\"" + value.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";
}
