// <copyright file="FecWriterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.Ledger.Fec;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class FecWriterTests
{
    private static readonly FiscalYear Year = new("FY2026", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));

    private readonly LedgerAccount _cash = new("512000", "Banque", LedgerAccountTypes.Asset, NormalBalances.Debit);
    private readonly LedgerAccount _sales = new("706000", "Prestations", LedgerAccountTypes.Revenue, NormalBalances.Credit);

    [Theory]
    [InlineData("123456789", null, "123456789")]
    [InlineData("123 456 789", null, "123456789")]
    [InlineData(null, "FR12123456789", "123456789")]
    [InlineData("12345", "fr12123456789", "123456789")]
    [InlineData("12345", "IT01234567890", FecWriter.UnknownSiren)]
    [InlineData(null, "FR1212345", FecWriter.UnknownSiren)]
    [InlineData(null, null, FecWriter.UnknownSiren)]
    public void Siren_ComesFromTheFiscalCodeOrTheFrenchVatNumber(string? fiscalCode, string? vatNumber, string expected) =>
        Assert.Equal(expected, FecWriter.Siren(fiscalCode, vatNumber));

    [Fact]
    public void FileName_IsTheSirenFecAndTheClosingDate() =>
        Assert.Equal("123456789FEC20261231.txt", FecWriter.FileName(Year, "123456789"));

    [Fact]
    public void FileName_RejectsNullArguments()
    {
        Assert.Throws<ArgumentNullException>(() => FecWriter.FileName(null!, "1"));
        Assert.Throws<ArgumentNullException>(() => FecWriter.FileName(Year, null!));
    }

    [Fact]
    public void Write_WritesTheHeaderAndOneTabSeparatedRowPerLine()
    {
        var entry = Entry(12);
        var lines = new[] { Line(entry, 2, _sales, 0m, 100m), Line(entry, 1, _cash, 100m, 0m) };

        var file = Write([entry], lines);
        var text = Encoding.UTF8.GetString(file.Content.Span);
        var rows = text.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

        Assert.Equal(("text/plain; charset=UTF-8", "123456789FEC20261231.txt"), (file.ContentType, file.FileName));
        Assert.NotEqual(0xEF, file.Content.Span[0]);
        Assert.Equal("JournalCode\tJournalLib\tEcritureNum\tEcritureDate\tCompteNum\tCompteLib\tCompAuxNum\tCompAuxLib\tPieceRef\tPieceDate\tEcritureLib\tDebit\tCredit\tEcritureLet\tDateLet\tValidDate\tMontantdevise\tIdevise", rows[0]);
        Assert.Equal(3, rows.Length);
        Assert.Equal("standard\tstandard\t12\t20260310\t512000\tBanque\t\t\tINV-1\t20260309\tSale\t100,00\t0,00\t\t\t20260310\t\t", rows[1]);
        Assert.StartsWith("standard\tstandard\t12\t20260310\t706000\tPrestations", rows[2], StringComparison.Ordinal);
        Assert.Contains("\t0,00\t100,00\t", rows[2], StringComparison.Ordinal);
    }

    [Fact]
    public void Write_UsesTheEntryNumberWhenTheJournalHasNeitherANumberNorADocument()
    {
        var entry = Entry(number: null, documentNumber: null);
        var line = Line(entry, 1, _cash, 5m, 0m);

        var rows = Rows(Write([entry], [line]));

        var cells = rows[1].Split('\t');
        Assert.Equal(("JE-1", "JE-1", "Sale"), (cells[2], cells[8], cells[10]));
    }

    [Fact]
    public void Write_AddsThePartnerTheClearingReferenceAndTheForeignAmount()
    {
        var entry = Entry(1);
        var partner = Guid.NewGuid();
        var line = new JournalLine(entry.Id, entry.PostingDate, 1, _cash.Id, "Payment", 0m, 80m, "USD", 0.5m, 0m, 40m);
        line.Partner("customer", partner);
        line.Clear(isCleared: true, "AA");

        var cells = Rows(Write([entry], [line], accountingCurrency: "EUR"))[1].Split('\t');

        Assert.Equal((partner.ToString("D"), "customer", "AA", "80,00", "USD"), (cells[6], cells[7], cells[13], cells[16], cells[17]));
        Assert.Equal(("0,00", "40,00"), (cells[11], cells[12]));
    }

    [Fact]
    public void Write_UsesTheDebitOfAForeignDebitLine()
    {
        var entry = Entry(1);
        var line = new JournalLine(entry.Id, entry.PostingDate, 1, _cash.Id, "Receipt", 30m, 0m, "USD", 1m, 30m, 0m);

        var cells = Rows(Write([entry], [line], accountingCurrency: "EUR"))[1].Split('\t');

        Assert.Equal(("30,00", "USD"), (cells[16], cells[17]));
    }

    [Fact]
    public void Write_NeverWritesAPartnerIdWithoutAPartnerType()
    {
        var entry = Entry(1);
        var line = Line(entry, 1, _cash, 1m, 0m);
        line.Partner(null, Guid.NewGuid());

        var cells = Rows(Write([entry], [line]))[1].Split('\t');

        Assert.Equal((string.Empty, string.Empty), (cells[6], cells[7]));
    }

    [Fact]
    public void Write_ReplacesTabsAndLineBreaksInTheTexts()
    {
        var entry = Entry(1);
        var line = Line(entry, 1, _cash, 1m, 0m, description: "a\tb\r\nc");

        var rows = Rows(Write([entry], [line]));

        Assert.Equal(2, rows.Length);
        Assert.Equal("a b  c", rows[1].Split('\t')[10]);
    }

    [Fact]
    public void Write_LeavesTheAccountColumnsEmptyForAnUnknownAccountAndUsesThePostingDateWhenNotPosted()
    {
        var entry = new JournalEntry(Guid.NewGuid(), "JE-9", new DateOnly(2026, 4, 1), new DateOnly(2026, 4, 1), "Held", JournalTypes.StatutoryLedger, JournalTypes.Standard);
        var line = new JournalLine(entry.Id, entry.PostingDate, 1, Guid.NewGuid(), "Orphan", 2m, 0m, "EUR", 1m, 2m, 0m);

        var cells = Rows(Write([entry], [line]))[1].Split('\t');

        Assert.Equal((string.Empty, string.Empty, "20260401"), (cells[4], cells[5], cells[15]));
    }

    [Fact]
    public void Write_WithoutEntriesWritesOnlyTheHeader() =>
        Assert.Single(Rows(Write([], [])));

    [Fact]
    public void Write_RejectsNullArguments()
    {
        var empty = Array.Empty<JournalLine>().ToLookup(l => l.JournalEntryId);
        var accounts = new Dictionary<Guid, LedgerAccount>();

        Assert.Throws<ArgumentNullException>(() => FecWriter.Write(Year, "1", null!, empty, accounts, "EUR"));
        Assert.Throws<ArgumentNullException>(() => FecWriter.Write(Year, "1", [], null!, accounts, "EUR"));
        Assert.Throws<ArgumentNullException>(() => FecWriter.Write(Year, "1", [], empty, null!, "EUR"));
    }

    private static string[] Rows(LedgerExportFile file) =>
        Encoding.UTF8.GetString(file.Content.Span).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);

    private static JournalEntry Entry(int? number, string? documentNumber = "INV-1")
    {
        var entry = new JournalEntry(Guid.NewGuid(), "JE-1", new DateOnly(2026, 3, 10), new DateOnly(2026, 3, 9), "Sale", JournalTypes.StatutoryLedger, JournalTypes.Standard);
        entry.LinkSource(sourceType: null, sourceId: null, documentNumber, batchId: null, recurringJournalId: null, workflowInstanceId: null);
        entry.Post(new DateTime(2026, 3, 10, 12, 0, 0, DateTimeKind.Utc), by: null);
        if (number is { } value)
        {
            entry.AssignNumber(Year.Id, value);
        }

        return entry;
    }

    private static JournalLine Line(JournalEntry entry, int number, LedgerAccount account, decimal debit, decimal credit, string description = "Sale") =>
        new(entry.Id, entry.PostingDate, number, account.Id, description, debit, credit, "EUR", 1m, debit, credit);

    private LedgerExportFile Write(IReadOnlyList<JournalEntry> entries, IReadOnlyList<JournalLine> lines, string accountingCurrency = "EUR") =>
        FecWriter.Write(Year, "123456789", entries, lines.ToLookup(l => l.JournalEntryId), new Dictionary<Guid, LedgerAccount> { [_cash.Id] = _cash, [_sales.Id] = _sales }, accountingCurrency);
}
