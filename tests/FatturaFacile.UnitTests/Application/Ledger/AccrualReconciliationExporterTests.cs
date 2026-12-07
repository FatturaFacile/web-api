// <copyright file="AccrualReconciliationExporterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using System.Text;
using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class AccrualReconciliationExporterTests
{
    private static readonly DateOnly Start = new(2026, 11, 1);
    private static readonly DateOnly End = new(2027, 2, 28);

    private readonly AccrualHarness _harness = new();

    [Theory]
    [InlineData("2026", "csv", "ratei-risconti-reconciliation-2026.csv")]
    [InlineData("2026", "xlsx", "ratei-risconti-reconciliation-2026.xlsx")]
    [InlineData("FY 2026/27!", "csv", "ratei-risconti-reconciliation-FY202627.csv")]
    [InlineData("///", "xlsx", "ratei-risconti-reconciliation-schedule.xlsx")]
    [InlineData("2026", "pdf", "ratei-risconti-reconciliation-2026.csv")]
    public void FileName_KeepsTheSafeCharactersOfTheYearAndTheKnownExtension(string year, string format, string expected) =>
        Assert.Equal(expected, AccrualReconciliationExporter.FileName(year, format));

    [Fact]
    public void FileName_RejectsANullYear() =>
        Assert.Throws<ArgumentNullException>(() => AccrualReconciliationExporter.FileName(null!, "csv"));

    [Fact]
    public void Formats_AreCsvAndXlsx() =>
        Assert.Equal(["csv", "xlsx"], AccrualReconciliationExporter.Formats);

    [Fact]
    public async Task ExportAsync_CsvStartsWithAByteOrderMarkAndTheQuotedHeader()
    {
        var file = await _harness.Exporter.ExportAsync(new AccrualSummaryFilters(), AccrualReconciliationExporter.Csv, CancellationToken.None);

        var bytes = file.Content.ToArray();
        Assert.Equal(Encoding.UTF8.GetPreamble(), bytes[..3]);
        Assert.Equal((AccrualReconciliationExporter.CsvContentType, "ratei-risconti-reconciliation-FY2026.csv"), (file.ContentType, file.FileName));
        var lines = Text(file).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        var header = Assert.Single(lines);
        Assert.StartsWith("\"fiscal_year\";\"cutoff_date\";\"reversal_date\"", header, StringComparison.Ordinal);
        Assert.EndsWith("\"reversal_journal_posting_date\"", header, StringComparison.Ordinal);
        Assert.Equal(28, header.Split(';').Length);
    }

    [Fact]
    public async Task ExportAsync_CsvWritesOneRowPerItemWithDecimalCommasAndNeutralisedText()
    {
        _harness.AddDefaults();
        _ = _harness.AddSalesLine("=SUM(A1)", 1200m, Start, End);

        var file = await _harness.Exporter.ExportAsync(new AccrualSummaryFilters(), AccrualReconciliationExporter.Csv, CancellationToken.None);

        var rows = Text(file).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal(2, rows.Length);
        var cells = rows[1].Split(';');
        Assert.Equal(28, cells.Length);
        Assert.Equal(["\"FY2026\"", "\"2026-12-31\"", "\"2027-01-01\"", "\"deferred_revenue\"", "\"sales_invoice_line\"", "\"'=SUM(A1)\""], cells[..6]);
        Assert.Equal(["\"1200,00\"", "\"610,00\"", "\"590,00\"", "\"calculated\""], cells[18..22]);
        Assert.Equal(["\"120\"", "\"61\"", "\"59\""], cells[14..17]);
        Assert.Equal(["\"4000\"", "\"Account 4000\"", "\"2300\"", "\"Account 2300\""], cells[8..12]);
        Assert.All(cells[22..], c => Assert.Equal("\"\"", c));
    }

    [Fact]
    public async Task ExportAsync_CsvKeepsTheJournalReferencesOfAClosedItem()
    {
        _harness.AddDefaults();
        _ = _harness.AddSalesLine("FA-1", 1200m, Start, End);
        var closed = await _harness.Closing.GenerateClosingEntriesAsync(new GenerateAccrualClosingEntriesCommand { AutoGenerateReversals = true }, CancellationToken.None);

        var file = await _harness.Exporter.ExportAsync(new AccrualSummaryFilters(), AccrualReconciliationExporter.Csv, CancellationToken.None);

        var text = Text(file);
        Assert.Contains(Assert.Single(closed.Posted).JournalEntryId.ToString("D"), text, StringComparison.Ordinal);
        Assert.Contains(Assert.Single(closed.Reversals.Reversed).ReversalJournalEntryId.ToString("D"), text, StringComparison.Ordinal);
        Assert.Contains("reversal_posted", text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExportAsync_XlsxIsAWorkbookWhoseTextIsNeverAFormula()
    {
        _harness.AddDefaults();
        _ = _harness.AddSalesLine("=SUM(A1)", 1200m, Start, End);

        var file = await _harness.Exporter.ExportAsync(new AccrualSummaryFilters(), AccrualReconciliationExporter.Xlsx, CancellationToken.None);

        Assert.Equal((AccrualReconciliationExporter.XlsxContentType, "ratei-risconti-reconciliation-FY2026.xlsx"), (file.ContentType, file.FileName));
        await using var archive = new ZipArchive(new MemoryStream(file.Content.ToArray()), ZipArchiveMode.Read);
        var content = string.Concat(archive.Entries.Select(Read));
        Assert.Contains("Reconciliation", content, StringComparison.Ordinal);
        Assert.Contains("=SUM(A1)", content, StringComparison.Ordinal);
        Assert.DoesNotContain("<f>", content, StringComparison.Ordinal);
        Assert.Contains("1200", content, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ExportAsync_FormatsThatAreNotXlsxFallBackToCsv()
    {
        var file = await _harness.Exporter.ExportAsync(new AccrualSummaryFilters(), "XLSX", CancellationToken.None);

        Assert.Equal(AccrualReconciliationExporter.CsvContentType, file.ContentType);
    }

    [Fact]
    public async Task ExportAsync_RejectsNullArguments()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Exporter.ExportAsync(null!, "csv", CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Exporter.ExportAsync(new AccrualSummaryFilters(), null!, CancellationToken.None));
    }

    private static string Text(LedgerExportFile file) => Encoding.UTF8.GetString(file.Content.Span[3..]);

    private static string Read(ZipArchiveEntry entry)
    {
        using var reader = new StreamReader(entry.Open(), Encoding.UTF8);
        return reader.ReadToEnd();
    }
}
