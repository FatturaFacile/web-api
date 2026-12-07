// <copyright file="LedgerSourcePosterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class LedgerSourcePosterTests
{
    private static readonly DateOnly Day = new(2026, 6, 15);

    private readonly PostingHarness _harness = new();

    [Fact]
    public async Task PostAsync_BooksTheEntryOfTheSourceDocument()
    {
        var source = Guid.NewGuid();

        var posted = await _harness.Poster.PostAsync(Source("sales_invoice", source), CancellationToken.None);

        Assert.Equal(("sales_invoice", source, "INV-1", Day, JournalStatuses.Posted), (posted.Entry.SourceDocumentType, posted.Entry.SourceDocumentId, posted.Entry.DocumentNumber, posted.Entry.PostingDate, posted.Entry.Status));
        Assert.Equal((100m, 100m), (posted.Lines.Sum(l => l.DebitAmount), posted.Lines.Sum(l => l.CreditAmount)));
    }

    [Fact]
    public async Task PostAsync_BooksTheSourceDocumentOnlyOnce()
    {
        var source = Guid.NewGuid();

        var first = await _harness.Poster.PostAsync(Source("sales_invoice", source), CancellationToken.None);
        var second = await _harness.Poster.PostAsync(Source("sales_invoice", source), CancellationToken.None);

        Assert.Equal(first.Entry.Id, second.Entry.Id);
        Assert.Single(_harness.Journals.Entries.Items);
        Assert.Equal(2, second.Lines.Count);
        Assert.Equal(2, _harness.Journals.Lines.Items.Count);
    }

    [Fact]
    public async Task PostAsync_KeepsDifferentSourcesApart()
    {
        var one = await _harness.Poster.PostAsync(Source("sales_invoice", Guid.NewGuid()), CancellationToken.None);
        var other = await _harness.Poster.PostAsync(Source("credit_note", Guid.NewGuid()), CancellationToken.None);

        Assert.NotEqual(one.Entry.Id, other.Entry.Id);
        Assert.Equal(2, _harness.Journals.Entries.Items.Count);
    }

    [Fact]
    public async Task PostAsync_RefusesADateWithoutAFiscalPeriod()
    {
        var source = Source("sales_invoice", Guid.NewGuid()) with { Date = new DateOnly(2035, 1, 1) };

        await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Poster.PostAsync(source, CancellationToken.None));

        Assert.Empty(_harness.Journals.Entries.Items);
    }

    [Fact]
    public async Task PostAsync_RefusesAnEntryThatDoesNotBalance()
    {
        var source = Source("sales_invoice", Guid.NewGuid()) with
        {
            Lines = [new JournalPostingLine { AccountId = _harness.Journals.Debit.Id, DebitAmount = 100m }],
        };

        await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Poster.PostAsync(source, CancellationToken.None));
    }

    [Fact]
    public async Task PostAsync_RejectsANullSource() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Poster.PostAsync(null!, CancellationToken.None));

    [Fact]
    public async Task FindAsync_AnswersNothingForADocumentThatBookedNothing() =>
        Assert.Null(await _harness.Poster.FindAsync("sales_invoice", Guid.NewGuid(), CancellationToken.None));

    [Fact]
    public async Task FindAsync_IgnoresTheReversalsThatCarryTheSameSource()
    {
        var source = Guid.NewGuid();
        var posted = await _harness.Poster.PostAsync(Source("sales_invoice", source), CancellationToken.None);
        _ = await _harness.Poster.ReverseAsync(posted.Entry.Id, new DateOnly(2026, 7, 1), "Mistake", CancellationToken.None);

        var found = await _harness.Poster.FindAsync("sales_invoice", source, CancellationToken.None);

        Assert.Equal(posted.Entry.Id, found?.Id);
    }

    [Fact]
    public async Task FindAsync_RejectsABlankSourceType() =>
        await Assert.ThrowsAsync<ArgumentException>(() => _harness.Poster.FindAsync(" ", Guid.NewGuid(), CancellationToken.None));

    [Fact]
    public async Task ReverseAsync_WritesTheStornoEntryOnTheDateOfTheReversal()
    {
        var posted = await _harness.Poster.PostAsync(Source("sales_invoice", Guid.NewGuid()), CancellationToken.None);

        var reversal = await _harness.Poster.ReverseAsync(posted.Entry.Id, new DateOnly(2026, 7, 1), "Mistake", CancellationToken.None);

        Assert.Equal((JournalTypes.Reversing, new DateOnly(2026, 7, 1)), (reversal.Entry.JournalType, reversal.Entry.PostingDate));
        Assert.Equal(posted.Lines.Sum(l => l.DebitAmount), reversal.Lines.Sum(l => l.CreditAmount));
    }

    private SourcePosting Source(string type, Guid id) => new(
        type,
        id,
        Day,
        "Document",
        [
            new JournalPostingLine { AccountId = _harness.Journals.Debit.Id, DebitAmount = 100m },
            new JournalPostingLine { AccountId = _harness.Journals.Credit.Id, CreditAmount = 100m },
        ],
        "INV-1");
}
