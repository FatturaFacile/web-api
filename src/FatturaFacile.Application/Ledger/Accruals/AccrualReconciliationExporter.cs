// <copyright file="AccrualReconciliationExporter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Ledger.Export;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// Generates the auditor reconciliation worksheet of the accruals and deferrals (Laravel "AccrualReconciliationExporter") as CSV (UTF-8
/// with a byte order mark, semicolons, CRLF, formula injection neutralised) or as a native .xlsx workbook (bold header, typed numeric
/// cells for the days and the amounts, text that is never written as a formula).
/// </summary>
/// <param name="schedule">The schedule service.</param>
public sealed partial class AccrualReconciliationExporter(AccrualScheduleService schedule)
{
    /// <summary>
    /// The CSV format.
    /// </summary>
    public const string Csv = "csv";

    /// <summary>
    /// The Excel workbook format.
    /// </summary>
    public const string Xlsx = "xlsx";

    /// <summary>
    /// The content type of an Excel workbook.
    /// </summary>
    public const string XlsxContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    /// <summary>
    /// The content type of the CSV file.
    /// </summary>
    public const string CsvContentType = "text/csv; charset=UTF-8";

    private static readonly string[] Columns =
    [
        "fiscal_year", "cutoff_date", "reversal_date", "accrual_type", "source_type", "document_number", "document_date", "description",
        "income_account_code", "income_account_name", "balance_sheet_account_code", "balance_sheet_account_name",
        "competence_start_date", "competence_end_date", "total_days", "period_days", "transitory_days", "currency",
        "total_amount", "recognized_amount", "transitory_amount", "status",
        "closing_journal_entry_id", "closing_journal_entry_number", "closing_journal_posting_date",
        "reversal_journal_entry_id", "reversal_journal_entry_number", "reversal_journal_posting_date",
    ];

    /// <summary>
    /// Gets the export formats.
    /// </summary>
    public static IReadOnlyList<string> Formats { get; } = [Csv, Xlsx];

    [GeneratedRegex("[^A-Za-z0-9_-]", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex UnsafeFileNameCharacters { get; }

    /// <summary>
    /// Builds the name of the file of a fiscal year.
    /// </summary>
    /// <param name="yearLabel">The label of the year.</param>
    /// <param name="format">The format.</param>
    /// <returns>The name, as "ratei-risconti-reconciliation-2026.csv".</returns>
    public static string FileName(string yearLabel, string format)
    {
        ArgumentNullException.ThrowIfNull(yearLabel);
        var safe = UnsafeFileNameCharacters.Replace(yearLabel, string.Empty);
        return "ratei-risconti-reconciliation-" + (safe.Length == 0 ? "schedule" : safe) + "." + (string.Equals(format, Xlsx, StringComparison.Ordinal) ? Xlsx : Csv);
    }

    /// <summary>
    /// Builds the worksheet of the schedule with the filters.
    /// </summary>
    /// <param name="filters">The filters.</param>
    /// <param name="format">The format: csv or xlsx.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The fiscal year does not exist.</exception>
    public Task<LedgerExportFile> ExportAsync(AccrualSummaryFilters filters, string format, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        ArgumentNullException.ThrowIfNull(format);
        return ExportCoreAsync(filters, format, cancellationToken);
    }

    private static string Neutralize(string? value) => LedgerAccountsExporter.Neutralize(value);

    private static string CsvCell(object? value) => "\"" + Neutralize(Convert.ToString(value, CultureInfo.InvariantCulture)).Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";

    private static string CsvLine(IEnumerable<object?> cells) => string.Join(';', cells.Select(CsvCell));

    private static string DecimalComma(string value) => value.Replace('.', ',');

    private static List<object?> Row(string yearLabel, AccrualItemDto item, bool raw) =>
    [
        yearLabel,
        item.CutoffDate,
        item.ReversalDate,
        item.AccrualType,
        item.SourceType,
        item.SourceDocumentNumber ?? string.Empty,
        item.DocumentDate ?? string.Empty,
        item.Description,
        item.IncomeStatementAccountCode ?? string.Empty,
        item.IncomeStatementAccountName ?? string.Empty,
        item.BalanceSheetAccountCode ?? string.Empty,
        item.BalanceSheetAccountName ?? string.Empty,
        item.CompetenceStartDate,
        item.CompetenceEndDate,
        item.TotalDays,
        item.PeriodDays,
        item.TransitoryDays,
        item.Currency,
        Amount(item.TotalAmount, raw),
        Amount(item.RecognizedAmount, raw),
        Amount(item.TransitoryAmount, raw),
        item.Status,
        item.ClosingJournalEntryId?.ToString("D", CultureInfo.InvariantCulture) ?? string.Empty,
        item.ClosingJournalEntryNumber ?? string.Empty,
        item.ClosingJournalPostingDate ?? string.Empty,
        item.ReversalJournalEntryId?.ToString("D", CultureInfo.InvariantCulture) ?? string.Empty,
        item.ReversalJournalEntryNumber ?? string.Empty,
        item.ReversalJournalPostingDate ?? string.Empty,
    ];

    private static object Amount(string value, bool raw) => raw ? AccrualAmounts.Parse(value) : DecimalComma(value);

    private static LedgerExportFile CsvFile(string yearLabel, IReadOnlyList<AccrualItemDto> items)
    {
        var text = new StringBuilder();
        _ = text.Append(CsvLine(Columns)).Append("\r\n");
        foreach (var item in items)
        {
            _ = text.Append(CsvLine(Row(yearLabel, item, raw: false))).Append("\r\n");
        }

        var preamble = Encoding.UTF8.GetPreamble();
        var body = Encoding.UTF8.GetBytes(text.ToString());
        var bytes = new byte[preamble.Length + body.Length];
        preamble.CopyTo(bytes, 0);
        body.CopyTo(bytes, preamble.Length);
        return new LedgerExportFile(bytes, CsvContentType, FileName(yearLabel, Csv));
    }

    private static LedgerExportFile Workbook(string yearLabel, IReadOnlyList<AccrualItemDto> items)
    {
        IReadOnlyList<IReadOnlyList<object?>> rows =
        [
            .. items.Select(item => (IReadOnlyList<object?>)[.. Row(yearLabel, item, raw: true).Select(CleanText)]),
        ];
        var bytes = new XlsxWorkbookWriter().AddSheet("Reconciliation", Columns, rows).ToArray();
        return new LedgerExportFile(bytes, XlsxContentType, FileName(yearLabel, Xlsx));
    }

    private static object? CleanText(object? value) => value is string text ? Neutralize(text) : value;

    private async Task<LedgerExportFile> ExportCoreAsync(AccrualSummaryFilters filters, string format, CancellationToken cancellationToken)
    {
        var summary = await schedule.SummaryAsync(filters, cancellationToken).ConfigureAwait(false);
        return string.Equals(format, Xlsx, StringComparison.Ordinal) ? Workbook(summary.YearLabel, summary.Items) : CsvFile(summary.YearLabel, summary.Items);
    }
}
