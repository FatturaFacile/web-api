// <copyright file="GeneralLedgerCsvWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Ledger.Export;

namespace FatturaFacile.Application.Ledger.GeneralLedgerBook;

/// <summary>
/// Writes the general ledger listing as a CSV file (Laravel "GeneralLedgerExportService::writeCsv"): a header, a row per line and a
/// totals row.
/// </summary>
public static class GeneralLedgerCsvWriter
{
    /// <summary>
    /// Writes the listing.
    /// </summary>
    /// <param name="entries">The lines.</param>
    /// <param name="dateFormat">The date format of the date column.</param>
    /// <param name="first">The first day of the listing.</param>
    /// <param name="last">The last day of the listing.</param>
    /// <returns>The CSV file.</returns>
    public static LedgerExportFile Write(IReadOnlyList<GeneralLedgerEntry> entries, string? dateFormat, DateOnly first, DateOnly last)
    {
        ArgumentNullException.ThrowIfNull(entries);
        StringBuilder text = new();
        _ = text.Append("date,entry_number,source,account_code,account_name,description,debit,credit\r\n");
        foreach (var entry in entries)
        {
            _ = text
                .Append(GeneralLedgerDateFormats.Format(entry.PostingDate, dateFormat)).Append(',')
                .Append(Quote(entry.EntryNumber)).Append(',')
                .Append(Quote(entry.Source ?? string.Empty)).Append(',')
                .Append(Quote(entry.AccountCode)).Append(',')
                .Append(Quote(entry.AccountName)).Append(',')
                .Append(Quote(entry.Description)).Append(',')
                .Append(Number(entry.Debit)).Append(',')
                .Append(Number(entry.Credit)).Append("\r\n");
        }

        var totals = GeneralLedgerPresenter.Totals(entries);
        _ = text.Append("total,,,,,,").Append(Number(totals.Debit)).Append(',').Append(Number(totals.Credit)).Append("\r\n");
        var name = $"general-ledger-{LedgerDateFormat.Day(first)}-{LedgerDateFormat.Day(last)}.csv";
        return new LedgerExportFile(Encoding.UTF8.GetBytes(text.ToString()), "text/csv", name);
    }

    private static string Number(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    private static string Quote(string value) => "\"" + value.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";
}
