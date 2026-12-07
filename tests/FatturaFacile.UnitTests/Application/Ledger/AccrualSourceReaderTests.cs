// <copyright file="AccrualSourceReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class AccrualSourceReaderTests
{
    private static readonly DateOnly Start = new(2026, 11, 1);
    private static readonly DateOnly End = new(2027, 2, 28);

    private readonly AccrualHarness _harness = new();

    [Fact]
    public async Task ReadAsync_WithoutDocumentsReadsNothing() =>
        Assert.Empty(await _harness.Sources.ReadAsync(CancellationToken.None));

    [Fact]
    public async Task ReadAsync_ASalesInvoiceLineIsRevenueAtItsNetAmount()
    {
        var (invoice, item) = _harness.AddSalesLine("FA-1", 1200m, Start, End);

        var line = Assert.Single(await _harness.Sources.ReadAsync(CancellationToken.None));

        Assert.Equal((AccrualSourceTypes.SalesInvoiceLine, "sales_invoice", invoice.Id, item.Id), (line.SourceType, line.SourceDocumentType, line.SourceDocumentId, line.SourceLineId));
        Assert.Equal(("FA-1", invoice.Date, "Support FA-1", 1200m), (line.SourceDocumentNumber, line.DocumentDate, line.Description, line.Amount));
        Assert.Equal((Start, End, "revenue"), (line.CompetenceStart, line.CompetenceEnd, line.Direction));
        Assert.Null(line.AccountId);
        Assert.Null(line.CostCenterId);
    }

    [Fact]
    public async Task ReadAsync_ACreditNoteAndASelfInvoiceOfTypeTd04AreCosts()
    {
        _ = _harness.AddSalesLine("NC-1", 100m, Start, End, InvoiceTypes.CreditNote);
        var (self, _) = _harness.AddSalesLine("FA-2", 200m, Start, End);
        self.MarkSelfInvoice("TD04", Guid.NewGuid(), vatNature: null);
        _ = _harness.AddSalesLine("FA-3", 300m, Start, End);

        var lines = await _harness.Sources.ReadAsync(CancellationToken.None);

        Assert.Equal(("cost", "cost", "revenue"), (lines[0].Direction, lines[1].Direction, lines[2].Direction));
    }

    [Fact]
    public async Task ReadAsync_ConvertsTheLineIntoTheAccountingCurrencyAndUsesItsAbsoluteValue()
    {
        var (invoice, _) = _harness.AddSalesLine("FA-4", -100m, Start, End);
        invoice.SetExchangeRate(1.1m, "ecb");

        var line = Assert.Single(await _harness.Sources.ReadAsync(CancellationToken.None));

        Assert.Equal(110m, line.Amount);
    }

    [Fact]
    public async Task ReadAsync_SkipsProformasDraftsOrphansAndEmptyLines()
    {
        _ = _harness.AddSalesLine("PF-1", 100m, Start, End, InvoiceTypes.Proforma);
        _ = _harness.AddSalesLine("FA-5", 100m, Start, End, approved: false);
        _ = _harness.AddSalesLine("FA-6", 0m, Start, End);
        var orphan = new InvoiceItem(Guid.NewGuid(), "Orphan", 1m, 50m, 22m);
        orphan.SetAmounts(0m, 50m);
        orphan.SetCompetencePeriod(Start, End);
        _harness.InvoiceItems.Items.Add(orphan);
        var withoutDates = new InvoiceItem(_harness.Invoices.Items[0].Id, "Undated", 1m, 50m, 22m);
        withoutDates.SetAmounts(0m, 50m);
        _harness.InvoiceItems.Items.Add(withoutDates);

        Assert.Empty(await _harness.Sources.ReadAsync(CancellationToken.None));
    }

    [Fact]
    public async Task ReadAsync_ASupplierInvoiceLineIsACostOnItsOwnOrItsInvoiceAccount()
    {
        var own = Guid.NewGuid();
        var inherited = Guid.NewGuid();
        var costCenter = Guid.NewGuid();
        var (first, firstLine) = _harness.AddPassiveLine("FT-1", 500m, Start, End);
        firstLine.SetCostAccount(own, "manual");
        first.SetCostAccount(inherited, "manual");
        first.StartApproval(costCenter, submittedBy: null);
        var (second, _) = _harness.AddPassiveLine("FT-2", 700m, Start, End);
        second.SetCostAccount(inherited, "manual");
        _ = _harness.AddPassiveLine("FT-3", 900m, Start, End);

        var lines = await _harness.Sources.ReadAsync(CancellationToken.None);

        Assert.Equal((AccrualSourceTypes.PassiveInvoiceLine, "passive_invoice", "cost", own, costCenter), (lines[0].SourceType, lines[0].SourceDocumentType, lines[0].Direction, lines[0].AccountId, lines[0].CostCenterId));
        Assert.Equal(("FT-1", "Rent FT-1", 500m), (lines[0].SourceDocumentNumber, lines[0].Description, lines[0].Amount));
        Assert.Equal(inherited, lines[1].AccountId);
        Assert.Null(lines[1].CostCenterId);
        Assert.Null(lines[2].AccountId);
    }

    [Fact]
    public async Task ReadAsync_ASupplierCreditNoteIsRevenueAndTheRateConverts()
    {
        var (invoice, _) = _harness.AddPassiveLine("NC-9", 100m, Start, End);
        invoice.SetKind("TD04", "USD");
        invoice.SetTerms(dueDate: null, exchangeRate: 0.5m);

        var line = Assert.Single(await _harness.Sources.ReadAsync(CancellationToken.None));

        Assert.Equal(("revenue", 50m), (line.Direction, line.Amount));
    }

    [Fact]
    public async Task ReadAsync_SkipsSupplierLinesWithoutInvoiceDatesOrAmount()
    {
        _ = _harness.AddPassiveLine("FT-4", 0m, Start, End);
        var orphan = new PassiveInvoiceLine(Guid.NewGuid(), 1, "Orphan", 10m, 10m, 22m);
        orphan.SetCompetence(Start, End);
        _harness.PassiveLines.Items.Add(orphan);
        _harness.PassiveLines.Items.Add(new PassiveInvoiceLine(_harness.PassiveInvoices.Items[0].Id, 2, "Undated", 10m, 10m, 22m));

        Assert.Empty(await _harness.Sources.ReadAsync(CancellationToken.None));
    }

    [Fact]
    public async Task ReadAsync_AJournalDebitOnAnExpenseAccountIsACost()
    {
        var posted = await _harness.PostCompetenceJournalAsync(800m, Start, End, lineDescription: "Annual fee", sourceType: "manual_import");

        var line = Assert.Single(await _harness.Sources.ReadAsync(CancellationToken.None));

        Assert.Equal((AccrualSourceTypes.JournalLine, "journal_entry", posted.Entry.Id, posted.Entry.EntryNumber), (line.SourceType, line.SourceDocumentType, line.SourceDocumentId, line.SourceDocumentNumber));
        Assert.Equal(("cost", 800m, "Annual fee", _harness.Expense.Id), (line.Direction, line.Amount, line.Description, line.AccountId));
        Assert.Equal(posted.Entry.PostingDate, line.DocumentDate);
        Assert.Equal(posted.Lines.Single(l => l.AccountId == _harness.Expense.Id).Id, line.SourceLineId);
    }

    [Fact]
    public async Task ReadAsync_AJournalCreditOnARevenueAccountIsRevenueAndTheEntryDescriptionStandsInForALineWithoutOne()
    {
        var posted = await _harness.PostCompetenceJournalAsync(500m, Start, End, revenue: true);

        var line = Assert.Single(await _harness.Sources.ReadAsync(CancellationToken.None));

        Assert.Equal(("revenue", 500m, posted.Entry.Description), (line.Direction, line.Amount, line.Description));
    }

    [Fact]
    public async Task ReadAsync_SkipsJournalsThatAreDraftsAdjustingOrCreatedByAnAccrualOrAnInvoice()
    {
        _ = await _harness.PostCompetenceJournalAsync(100m, Start, End, status: JournalStatuses.Draft);
        _ = await _harness.PostCompetenceJournalAsync(100m, Start, End, journalType: JournalTypes.Adjusting);
        _ = await _harness.PostCompetenceJournalAsync(100m, Start, End, sourceType: JournalTypes.AccrualSource);
        _ = await _harness.PostCompetenceJournalAsync(100m, Start, End, sourceType: "sales_invoice");

        Assert.Empty(await _harness.Sources.ReadAsync(CancellationToken.None));
    }

    [Fact]
    public async Task ReadAsync_ListsTheSalesThenTheSupplierThenTheJournalLines()
    {
        await _harness.PostCompetenceJournalAsync(100m, Start, End);
        _ = _harness.AddPassiveLine("FT-5", 100m, Start, End);
        _ = _harness.AddSalesLine("FA-7", 100m, Start, End);

        var lines = await _harness.Sources.ReadAsync(CancellationToken.None);

        Assert.Equal([AccrualSourceTypes.SalesInvoiceLine, AccrualSourceTypes.PassiveInvoiceLine, AccrualSourceTypes.JournalLine], lines.Select(l => l.SourceType));
    }
}
