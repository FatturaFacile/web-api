// <copyright file="VatLedgerReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class VatLedgerReaderTests
{
    private readonly VatSettlementHarness _harness = new();

    [Fact]
    public async Task RowsAsync_ReadsThePostedLinesOfTheAccountsInThePeriodOldestFirst()
    {
        _ = await _harness.PostSaleAsync(new DateOnly(2026, 3, 20), 500m);
        _ = await _harness.PostSaleAsync(new DateOnly(2026, 3, 10), 1000m);

        var rows = await _harness.Reader.RowsAsync([_harness.OutputVat.Id], new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), CancellationToken.None);

        Assert.Equal([new DateOnly(2026, 3, 10), new DateOnly(2026, 3, 20)], rows.Select(r => r.PostingDate));
        var first = rows[0];
        Assert.Equal((_harness.OutputVat.Id, "2200", 0m, 220m, 1000m, 22m, "standard", "Sale"), (first.AccountId, first.AccountCode, first.Debit, first.Credit, first.VatBase, first.VatRate, first.VatTreatment, first.Description));
    }

    [Fact]
    public async Task RowsAsync_LeavesOutTheDaysOutsideThePeriod()
    {
        _ = await _harness.PostSaleAsync(new DateOnly(2026, 2, 28), 1000m);
        _ = await _harness.PostSaleAsync(new DateOnly(2026, 4, 1), 1000m);

        var rows = await _harness.Reader.RowsAsync([_harness.OutputVat.Id], new DateOnly(2026, 3, 1), new DateOnly(2026, 3, 31), CancellationToken.None);

        Assert.Empty(rows);
    }

    [Fact]
    public async Task RowsAsync_LeavesOutDraftsOtherBooksAndTheSettlementEntries()
    {
        var date = new DateOnly(2026, 3, 10);
        var vat = new JournalPostingLine { AccountId = _harness.OutputVat.Id, CreditAmount = 22m };
        var cash = new JournalPostingLine { AccountId = _harness.Journals.Debit.Id, DebitAmount = 22m };
        _ = await _harness.Journals.Posting.CreateAndPostAsync(_harness.Journals.Request(date) with { Status = JournalStatuses.Draft, Lines = [vat, cash] }, _harness.Ledger.UserId, CancellationToken.None);
        _ = await _harness.Journals.Posting.CreateAndPostAsync(_harness.Journals.Request(date) with { LedgerType = JournalTypes.TaxLedger, Lines = [vat, cash] }, _harness.Ledger.UserId, CancellationToken.None);
        _ = await _harness.Journals.Posting.CreateAndPostAsync(_harness.Journals.Request(date) with { SourceDocumentType = JournalTypes.VatSettlementSource, Lines = [vat, cash] }, _harness.Ledger.UserId, CancellationToken.None);
        _ = await _harness.Journals.Posting.CreateAndPostAsync(_harness.Journals.Request(date) with { SourceDocumentType = JournalTypes.VatSettlementPaymentSource, Lines = [vat, cash] }, _harness.Ledger.UserId, CancellationToken.None);
        _ = await _harness.PostSaleAsync(date, 100m);

        var rows = await _harness.Reader.RowsAsync([_harness.OutputVat.Id], date, date, CancellationToken.None);

        var row = Assert.Single(rows);
        Assert.Equal(22m, row.Credit);
    }

    [Fact]
    public async Task RowsAsync_WithoutAccountsReadsNothing()
    {
        var rows = await _harness.Reader.RowsAsync([], new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31), CancellationToken.None);

        Assert.Empty(rows);
        Assert.Equal(0, _harness.Ledger.Executor.ListCalls);
    }

    [Fact]
    public Task RowsAsync_RefusesMissingAccounts() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Reader.RowsAsync(null!, default, default, CancellationToken.None));
}
