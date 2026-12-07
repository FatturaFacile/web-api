// <copyright file="GrIrJournalPosterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.GrIrClosings;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GrIrJournalPosterTests
{
    private static readonly DateOnly End = new(2026, 11, 30);

    private readonly PostingHarness _harness = new();

    [Fact]
    public async Task PostAccrualAsync_DebitsTheClearingAndCreditsTheAccruedAccountOnThePeriodEnd()
    {
        var clearing = _harness.Ledger.AddAccount("2010");
        var accrued = _harness.Ledger.AddAccount("2020", type: LedgerAccountTypes.Liability);
        var run = Run(40m);

        var entryId = await Poster().PostAccrualAsync(run, CancellationToken.None);

        var entry = Assert.Single(_harness.Journals.Entries.Items);
        Assert.Equal(entry.Id, entryId);
        Assert.Equal((JournalTypes.GrIrClosingSource, run.Id, End), (entry.SourceDocumentType, entry.SourceDocumentId, entry.PostingDate));
        Assert.Equal((40m, -40m), (_harness.NetDebit(clearing), _harness.NetDebit(accrued)));
    }

    [Fact]
    public async Task PostAccrualAsync_BooksAClosingOnlyOnce()
    {
        _ = _harness.Ledger.AddAccount("2010");
        _ = _harness.Ledger.AddAccount("2020", type: LedgerAccountTypes.Liability);
        var run = Run(40m);

        var first = await Poster().PostAccrualAsync(run, CancellationToken.None);
        var second = await Poster().PostAccrualAsync(run, CancellationToken.None);

        Assert.Equal(first, second);
        Assert.Single(_harness.Journals.Entries.Items);
    }

    [Fact]
    public async Task PostAccrualAsync_BooksNothingForAClosingWithoutAccrual()
    {
        Assert.Null(await Poster().PostAccrualAsync(Run(0m), CancellationToken.None));
        Assert.Empty(_harness.Journals.Entries.Items);
    }

    [Fact]
    public async Task PostAccrualAsync_RefusesAClearingAccountThatIsNotInTheChart()
    {
        _ = _harness.Ledger.AddAccount("2020", type: LedgerAccountTypes.Liability);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Poster().PostAccrualAsync(Run(40m), CancellationToken.None));

        Assert.Contains("2010", Assert.Single(error.Errors["ledger"]), StringComparison.Ordinal);
    }

    [Fact]
    public async Task PostAccrualAsync_RefusesAnAccruedAccountThatIsNotInTheChart()
    {
        _ = _harness.Ledger.AddAccount("2010");

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Poster().PostAccrualAsync(Run(40m), CancellationToken.None));

        Assert.Contains("2020", Assert.Single(error.Errors["ledger"]), StringComparison.Ordinal);
    }

    [Fact]
    public async Task PostAccrualAsync_RefusesAPeriodEndWithoutAFiscalPeriod()
    {
        _ = _harness.Ledger.AddAccount("2010");
        _ = _harness.Ledger.AddAccount("2020", type: LedgerAccountTypes.Liability);
        var run = new GrIrClosingRun("2035-11", new DateOnly(2035, 11, 30), "EUR");
        run.Close(("oic", "2010", "2020"), 40m, 1, DateTime.UtcNow, null);

        await Assert.ThrowsAsync<RequestValidationException>(() => Poster().PostAccrualAsync(run, CancellationToken.None));
    }

    [Fact]
    public async Task PostReversalAsync_ReversesTheEntryTheClosingLinked()
    {
        _ = _harness.Ledger.AddAccount("2010");
        var accrued = _harness.Ledger.AddAccount("2020", type: LedgerAccountTypes.Liability);
        var run = Run(40m);
        run.LinkJournalEntry(await Poster().PostAccrualAsync(run, CancellationToken.None));

        var reversalId = await Poster().PostReversalAsync(run, new DateOnly(2026, 12, 1), "Invoice arrived", CancellationToken.None);

        var reversal = _harness.Journals.Entries.Items.Single(e => e.Id == reversalId);
        Assert.Equal((JournalTypes.Reversing, new DateOnly(2026, 12, 1)), (reversal.JournalType, reversal.PostingDate));
        Assert.Equal(0m, _harness.NetDebit(accrued));
    }

    [Fact]
    public async Task PostReversalAsync_FindsTheEntryByItsSourceWhenTheClosingIsNotLinked()
    {
        _ = _harness.Ledger.AddAccount("2010");
        _ = _harness.Ledger.AddAccount("2020", type: LedgerAccountTypes.Liability);
        var run = Run(40m);
        var accrual = await Poster().PostAccrualAsync(run, CancellationToken.None);

        var reversalId = await Poster().PostReversalAsync(run, new DateOnly(2026, 12, 1), null, CancellationToken.None);

        Assert.NotNull(reversalId);
        Assert.NotEqual(accrual, reversalId);
    }

    [Fact]
    public async Task PostReversalAsync_AnswersNothingWhenTheAccrualWasNeverBooked() =>
        Assert.Null(await Poster().PostReversalAsync(Run(0m), new DateOnly(2026, 12, 1), null, CancellationToken.None));

    [Fact]
    public async Task Methods_RejectANullClosing()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => Poster().PostAccrualAsync(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Poster().PostReversalAsync(null!, End, null, CancellationToken.None));
    }

    private static GrIrClosingRun Run(decimal total)
    {
        var run = new GrIrClosingRun("2026-11", End, "EUR");
        run.Close(("oic", "2010", "2020"), total, total > 0m ? 1 : 0, DateTime.UtcNow, null);
        return run;
    }

    private GrIrJournalPoster Poster() => new(_harness.Poster, _harness.Ledger.Accounts);
}
