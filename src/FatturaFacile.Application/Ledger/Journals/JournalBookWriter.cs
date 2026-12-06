// <copyright file="JournalBookWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Writes the CSV of the libro giornale (Laravel "JournalBookExporter" and "ExcelCsvWriter"): semicolons, every cell quoted, UTF-8 with a
/// byte order mark, CRLF and decimal commas. debit and credit are in the accounting currency of the tenant; the transaction currency,
/// amounts and rate of each line follow.
/// </summary>
public static class JournalBookWriter
{
    private static readonly string[] Columns =
    [
        "journal_number", "posting_date", "entry_number", "document_date", "document_number", "journal_type", "status",
        "entry_description", "line_number", "account_code", "account_name", "line_description", "debit", "credit", "currency",
        "transaction_currency", "transaction_debit", "transaction_credit", "exchange_rate",
    ];

    /// <summary>
    /// Gets the file name of the export of a fiscal year.
    /// </summary>
    /// <param name="year">The fiscal year.</param>
    /// <returns>The file name, as "libro-giornale-FY2026.csv".</returns>
    public static string FileName(FiscalYear year)
    {
        ArgumentNullException.ThrowIfNull(year);
        return "libro-giornale-" + (string.IsNullOrEmpty(year.YearCode) ? year.Id.ToString("D", CultureInfo.InvariantCulture) : year.YearCode) + ".csv";
    }

    /// <summary>
    /// Writes the CSV of the entries of a year.
    /// </summary>
    /// <param name="year">The fiscal year.</param>
    /// <param name="entries">The posted entries, in order.</param>
    /// <param name="linesByEntry">The lines of each entry by line number.</param>
    /// <param name="accountsById">The accounts of the lines.</param>
    /// <param name="accountingCurrency">The accounting currency of the tenant.</param>
    /// <returns>The file.</returns>
    public static LedgerExportFile Write(
        FiscalYear year,
        IReadOnlyList<JournalEntry> entries,
        ILookup<Guid, JournalLine> linesByEntry,
        IReadOnlyDictionary<Guid, LedgerAccount> accountsById,
        string accountingCurrency)
    {
        ArgumentNullException.ThrowIfNull(year);
        ArgumentNullException.ThrowIfNull(entries);
        ArgumentNullException.ThrowIfNull(linesByEntry);
        ArgumentNullException.ThrowIfNull(accountsById);
        var text = new StringBuilder();
        _ = text.Append(CsvLine(Columns)).Append("\r\n");
        foreach (var entry in entries)
        {
            foreach (var line in linesByEntry[entry.Id].OrderBy(l => l.LineNumber))
            {
                var account = accountsById.GetValueOrDefault(line.AccountId);
                _ = text.Append(CsvLine(Row(entry, line, account, accountingCurrency))).Append("\r\n");
            }
        }

        var bytes = new byte[Encoding.UTF8.GetPreamble().Length + Encoding.UTF8.GetByteCount(text.ToString())];
        var preamble = Encoding.UTF8.GetPreamble();
        preamble.CopyTo(bytes, 0);
        _ = Encoding.UTF8.GetBytes(text.ToString(), 0, text.Length, bytes, preamble.Length);
        return new LedgerExportFile(bytes, "text/csv; charset=UTF-8", FileName(year));
    }

    private static string Amount(decimal value) =>
        decimal.Round(value, 2, MidpointRounding.AwayFromZero).ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',');

    private static string CsvLine(IEnumerable<string> cells) =>
        string.Join(';', cells.Select(cell => "\"" + LedgerAccountsExporter.Neutralize(cell).Replace("\"", "\"\"", StringComparison.Ordinal) + "\""));

    private static string[] Row(JournalEntry entry, JournalLine line, LedgerAccount? account, string accountingCurrency) =>
    [
        entry.JournalNumber?.ToString(CultureInfo.InvariantCulture) ?? string.Empty,
        LedgerDateFormat.Day(entry.PostingDate),
        entry.EntryNumber,
        LedgerDateFormat.Day(entry.DocumentDate),
        entry.DocumentNumber ?? string.Empty,
        entry.JournalType,
        entry.Status,
        entry.Description,
        line.LineNumber.ToString(CultureInfo.InvariantCulture),
        account?.AccountCode ?? string.Empty,
        account?.Name ?? string.Empty,
        line.Description,
        Amount(line.LedgerDebit()),
        Amount(line.LedgerCredit()),
        accountingCurrency,
        line.Currency,
        Amount(line.DebitAmount),
        Amount(line.CreditAmount),
        line.ExchangeRate.ToString("0.000000", CultureInfo.InvariantCulture).Replace('.', ','),
    ];
}
