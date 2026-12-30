// <copyright file="ExportConsolidationXlsxQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Export;
using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="ExportConsolidationXlsxQuery"/>.</summary>
/// <param name="worksheets">The stored results.</param>
/// <param name="matrix">The matrix.</param>
/// <param name="journalViews">The account names.</param>
/// <param name="translator">The dictionary.</param>
public sealed class ExportConsolidationXlsxQueryHandler(GroupWorksheetService worksheets, GroupMatrixBuilder matrix, GroupJournalViews journalViews, ITranslator translator)
    : IRequestHandler<ExportConsolidationXlsxQuery, GroupExportFile>
{
    private const string ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    /// <inheritdoc/>
    public Task<GroupExportFile> Handle(ExportConsolidationXlsxQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IReadOnlyList<object?> MatrixRow(IReadOnlyList<MatrixColumnDto> columns, MatrixRowDto row) =>
    [
        GroupExportNames.Cell(row.AccountCode + " " + row.AccountName),
        .. columns.Select(c => (object?)GroupWorksheetBalances.Parse(row.Cells[c.Key])),
    ];

    private async Task<GroupExportFile> HandleCoreAsync(ExportConsolidationXlsxQuery request, CancellationToken cancellationToken)
    {
        var worksheet = await worksheets.LoadAsync(request.PerimeterId, cancellationToken).ConfigureAwait(false);
        var table = await matrix.BuildAsync(worksheet, cancellationToken).ConfigureAwait(false);
        var statements = GroupStatementBuilder.Build(worksheet.Cells[GroupWorksheetBalances.Final], worksheet.Opening, worksheet.Natures);
        var workbook = new XlsxWorkbookWriter();
        await AddMatrixAsync(workbook, table, cancellationToken).ConfigureAwait(false);
        await AddStatementAsync(workbook, "SHEET_BALANCE_SHEET", "Balance sheet", statements.BalanceSheet.Rows, cancellationToken).ConfigureAwait(false);
        await AddStatementAsync(workbook, "SHEET_INCOME_STATEMENT", "Income statement", statements.IncomeStatement.Rows, cancellationToken).ConfigureAwait(false);
        if (statements.CashFlow.Available)
        {
            await AddStatementAsync(workbook, "SHEET_CASH_FLOW", "Cash flow", statements.CashFlow.Rows, cancellationToken).ConfigureAwait(false);
        }

        await AddJournalsAsync(workbook, worksheet, cancellationToken).ConfigureAwait(false);
        return new GroupExportFile(GroupExportNames.File(worksheet.Perimeter, "xlsx"), ContentType, workbook.ToArray());
    }

    private async Task<string> TextAsync(string key, string fallback, CancellationToken cancellationToken) =>
        await translator.TranslateAsync(key, locale: null, parameters: null, cancellationToken).ConfigureAwait(false) is { } text && !string.Equals(text, key, StringComparison.Ordinal)
            ? text
            : fallback;

    private async Task AddMatrixAsync(XlsxWorkbookWriter workbook, MatrixDto table, CancellationToken cancellationToken)
    {
        List<string> header = [await TextAsync("CONS.EXPORT.ACCOUNT", "Account", cancellationToken).ConfigureAwait(false)];
        foreach (var column in table.Columns)
        {
            header.Add(GroupExportNames.Cell(column.Label ?? await TextAsync("CONS.COL." + column.Type.ToUpperInvariant(), column.Type, cancellationToken).ConfigureAwait(false)));
        }

        List<IReadOnlyList<object?>> rows = [.. table.Rows.Select(r => MatrixRow(table.Columns, r))];
        var name = await TextAsync("CONS.EXPORT.SHEET_MATRIX", "Matrix", cancellationToken).ConfigureAwait(false);
        _ = workbook.AddSheet(GroupExportNames.Sheet(name), header, rows);
    }

    private async Task AddStatementAsync(XlsxWorkbookWriter workbook, string sheetKey, string fallback, IReadOnlyList<StatementRowDto> statement, CancellationToken cancellationToken)
    {
        List<IReadOnlyList<object?>> rows = [];
        foreach (var row in statement)
        {
            var label = row.LabelKey is null ? row.Label ?? string.Empty : await TextAsync(row.LabelKey, row.AccountCode ?? row.Key, cancellationToken).ConfigureAwait(false);
            rows.Add([GroupExportNames.Cell(new string(' ', row.Level * 2) + label), GroupWorksheetBalances.Parse(row.Amount)]);
        }

        var name = await TextAsync("CONS.EXPORT." + sheetKey, fallback, cancellationToken).ConfigureAwait(false);
        string[] header =
        [
            await TextAsync("CONS.EXPORT.ACCOUNT", "Account", cancellationToken).ConfigureAwait(false),
            await TextAsync("CONS.COL.FINAL", "Final", cancellationToken).ConfigureAwait(false),
        ];
        _ = workbook.AddSheet(GroupExportNames.Sheet(name), header, rows);
    }

    private async Task AddJournalsAsync(XlsxWorkbookWriter workbook, GroupWorksheet worksheet, CancellationToken cancellationToken)
    {
        List<string> header = [];
        foreach (var (key, fallback) in new[] { ("JOURNAL_NUMBER", "Number"), ("PHASE", "Phase"), ("DESCRIPTION", "Description"), ("ACCOUNT", "Account"), ("DEBIT", "Debit"), ("CREDIT", "Credit"), ("FORMULA", "Formula") })
        {
            header.Add(await TextAsync("CONS.EXPORT." + key, fallback, cancellationToken).ConfigureAwait(false));
        }

        List<IReadOnlyList<object?>> rows = [];
        foreach (var journal in worksheet.Journals)
        {
            var phase = await TextAsync("CONS.ENUM.PHASE." + journal.Phase.ToUpperInvariant(), journal.Phase, cancellationToken).ConfigureAwait(false);
            foreach (var line in worksheet.JournalLines[journal.Id])
            {
                var account = await journalViews.AccountNameAsync(line.AccountCode, cancellationToken).ConfigureAwait(false);
                rows.Add(
                [
                    GroupExportNames.Cell(journal.Number),
                    GroupExportNames.Cell(phase),
                    GroupExportNames.Cell(journal.Description),
                    GroupExportNames.Cell(line.AccountCode + " " + account),
                    line.Debit,
                    line.Credit,
                    GroupExportNames.Cell(line.Formula),
                ]);
            }
        }

        var name = await TextAsync("CONS.EXPORT.SHEET_JOURNALS", "Journals", cancellationToken).ConfigureAwait(false);
        _ = workbook.AddSheet(GroupExportNames.Sheet(name), header, rows);
    }
}
