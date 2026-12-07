// <copyright file="AuditTrailCsvWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Ledger.Export;

namespace FatturaFacile.Application.Ledger.AuditTrail;

/// <summary>
/// Writes the audit trail as CSV (Laravel "ExcelCsvWriter" layout): semicolons, every cell quoted, UTF-8 with a byte order mark and CRLF.
/// Text that a spreadsheet could read as a formula is neutralized.
/// </summary>
public static class AuditTrailCsvWriter
{
    /// <summary>
    /// The content type of the file.
    /// </summary>
    public const string ContentType = "text/csv; charset=UTF-8";

    private static readonly string[] Columns =
    [
        "occurred_at", "event", "user_id", "journal_entry_id", "entry_number", "journal_number", "journal_type", "status", "description", "amount",
    ];

    /// <summary>
    /// Gets the file name of the export of a range of days.
    /// </summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <returns>The file name, as "audit-trail-2026-01-01-2026-12-31.csv".</returns>
    public static string FileName(DateOnly from, DateOnly to) =>
        "audit-trail-" + LedgerDateFormat.Day(from) + "-" + LedgerDateFormat.Day(to) + ".csv";

    /// <summary>
    /// Writes the CSV of the events.
    /// </summary>
    /// <param name="rows">The events.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <returns>The file.</returns>
    public static LedgerExportFile Write(IReadOnlyList<AuditTrailRowDto> rows, DateOnly from, DateOnly to)
    {
        ArgumentNullException.ThrowIfNull(rows);
        var text = new StringBuilder();
        _ = text.Append(CsvLine(Columns)).Append("\r\n");
        foreach (var row in rows)
        {
            _ = text.Append(CsvLine(Cells(row))).Append("\r\n");
        }

        var preamble = Encoding.UTF8.GetPreamble();
        var body = Encoding.UTF8.GetBytes(text.ToString());
        var bytes = new byte[preamble.Length + body.Length];
        preamble.CopyTo(bytes, 0);
        body.CopyTo(bytes, preamble.Length);
        return new LedgerExportFile(bytes, ContentType, FileName(from, to));
    }

    private static string CsvLine(IEnumerable<string> cells) =>
        string.Join(';', cells.Select(cell => "\"" + LedgerAccountsExporter.Neutralize(cell).Replace("\"", "\"\"", StringComparison.Ordinal) + "\""));

    private static string[] Cells(AuditTrailRowDto row) =>
    [
        row.OccurredAt,
        row.Event,
        row.UserId?.ToString("D", CultureInfo.InvariantCulture) ?? string.Empty,
        row.JournalEntryId.ToString("D", CultureInfo.InvariantCulture),
        row.EntryNumber,
        row.JournalNumber?.ToString(CultureInfo.InvariantCulture) ?? string.Empty,
        row.JournalType,
        row.Status,
        row.Description,
        row.Amount.Replace('.', ','),
    ];
}
