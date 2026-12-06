// <copyright file="ExportJournalBookQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ExportJournalBookQueryHandlerTests
{
    private static readonly DateOnly March = new(2026, 3, 31);

    private readonly JournalHarness _harness = new();
    private readonly ExportJournalBookQueryHandler _handler;

    public ExportJournalBookQueryHandlerTests()
    {
        _handler = new ExportJournalBookQueryHandler(_harness.Ledger.FiscalYears, _harness.Entries, _harness.Lines, _harness.Ledger.Accounts, _harness.Currency);
    }

    [Fact]
    public async Task Handle_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _handler.Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_UnknownYear_IsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _handler.Handle(new ExportJournalBookQuery { FiscalYearId = Guid.NewGuid() }, CancellationToken.None));

    [Fact]
    public async Task Handle_WritesOneRowPerLineOfThePostedJournalsInOrder()
    {
        _ = await _harness.PostAsync(new DateOnly(2026, 4, 2), 50m);
        _ = await _harness.PostAsync(March, 100m);
        _ = await _harness.PostAsync(March, 7m, JournalStatuses.Draft);

        var file = await _handler.Handle(new ExportJournalBookQuery { FiscalYearId = _harness.Year.Id }, CancellationToken.None);

        Assert.Equal(("libro-giornale-FY2026.csv", "text/csv; charset=UTF-8"), (file.FileName, file.ContentType));
        var rows = Rows(file);
        Assert.Equal(5, rows.Length);
        Assert.StartsWith("\"journal_number\";\"posting_date\";\"entry_number\"", rows[0], StringComparison.Ordinal);
        Assert.Equal(["\"2\"", "\"2026-03-31\""], rows[1].Split(';').Take(2));
        Assert.Equal(["\"1\"", "\"2026-04-02\""], rows[3].Split(';').Take(2));
        var cells = rows[1].Split(';');
        Assert.Equal(["\"1100\"", "\"Account 1100\"", "\"Sale\"", "\"100,00\"", "\"0,00\"", "\"EUR\"", "\"EUR\"", "\"100,00\"", "\"0,00\"", "\"1,000000\""], cells[9..]);
    }

    [Fact]
    public async Task Handle_StartsWithTheByteOrderMarkAndEndsRowsWithCrlf()
    {
        _ = await _harness.PostAsync(March);

        var file = await _handler.Handle(new ExportJournalBookQuery { FiscalYearId = _harness.Year.Id }, CancellationToken.None);

        var bytes = file.Content.ToArray();
        Assert.Equal(Encoding.UTF8.GetPreamble(), bytes[..3]);
        Assert.EndsWith("\r\n", Encoding.UTF8.GetString(bytes), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Handle_FiltersByDatesAndLeavesOutUnnumberedAndForeignYears()
    {
        _ = await _harness.PostAsync(March);
        _ = await _harness.PostAsync(new DateOnly(2026, 6, 1));
        var orphan = new JournalEntry(_harness.Ledger.FiscalPeriods.Items[0].Id, "JE-O", March, March, "Orphan", "statutory", "standard");
        orphan.Post(_harness.Ledger.Now, by: null);
        _harness.Entries.Items.Add(orphan);

        var file = await _handler.Handle(new ExportJournalBookQuery { FiscalYearId = _harness.Year.Id, From = new DateOnly(2026, 3, 1), To = new DateOnly(2026, 3, 31) }, CancellationToken.None);

        Assert.Equal(3, Rows(file).Length);
    }

    [Fact]
    public async Task Handle_NeutralizesFormulasAndKeepsAnEmptyYearToItsHeader()
    {
        var empty = await _handler.Handle(new ExportJournalBookQuery { FiscalYearId = _harness.Year.Id }, CancellationToken.None);
        Assert.Single(Rows(empty));
        var request = _harness.Request(March) with { Description = "=SUM(A1)" };
        _ = await _harness.Posting.CreateAndPostAsync(request, actor: null, CancellationToken.None);

        var file = await _handler.Handle(new ExportJournalBookQuery { FiscalYearId = _harness.Year.Id }, CancellationToken.None);

        Assert.Contains("\"'=SUM(A1)\"", Rows(file)[1], StringComparison.Ordinal);
    }

    [Fact]
    public void JournalBookWriter_UsesTheYearCodeOrItsIdAsTheFileName()
    {
        Assert.Equal("libro-giornale-FY2026.csv", JournalBookWriter.FileName(_harness.Year));
        Assert.Throws<ArgumentNullException>(() => JournalBookWriter.FileName(null!));
        Assert.Throws<ArgumentNullException>(() => JournalBookWriter.Write(null!, [], Array.Empty<JournalLine>().ToLookup(l => l.Id), new Dictionary<Guid, LedgerAccount>(), "EUR"));
    }

    private static string[] Rows(LedgerExportFile file) =>
        Encoding.UTF8.GetString(file.Content.ToArray()).TrimStart((char)0xFEFF).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
}
