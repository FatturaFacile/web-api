// <copyright file="JournalLetteringServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Ledger.Letterings;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class JournalLetteringServiceTests
{
    private static readonly DateOnly March = new(2026, 3, 31);

    private readonly JournalHarness _harness = new();
    private readonly InMemoryRepository<JournalLineLettering> _letterings = new();

    [Fact]
    public async Task LetterAsync_GivesTheFirstCodeToLinesThatCancelOut()
    {
        var lines = await CancellingLinesAsync();

        var result = await Service().LetterAsync(lines, March, CancellationToken.None);

        Assert.Equal(("AA", "2026-03-31", 2), (result.LetteringCode, result.LetteredOn, result.Lines));
        Assert.Equal(2, _letterings.Items.Count);
    }

    [Fact]
    public async Task LetterAsync_TheNextLetteringGetsTheNextCode()
    {
        var first = await CancellingLinesAsync();
        var second = await CancellingLinesAsync();

        _ = await Service().LetterAsync(first, March, CancellationToken.None);
        var result = await Service().LetterAsync(second, March, CancellationToken.None);

        Assert.Equal("AB", result.LetteringCode);
    }

    [Fact]
    public async Task LetterAsync_RefusesLinesThatAreLetteredAlready()
    {
        var lines = await CancellingLinesAsync();
        _ = await Service().LetterAsync(lines, March, CancellationToken.None);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Service().LetterAsync(lines, March, CancellationToken.None));

        Assert.Contains(LetteringErrors.Field, error.Errors.Keys);
    }

    [Fact]
    public async Task LetterAsync_RefusesLinesThatDoNotCancelOut()
    {
        var sale = await _harness.PostAsync(March);
        var other = await _harness.PostAsync(March, amount: 50m);
        var lines = new[] { LineOf(sale, _harness.Debit), LineOf(other, _harness.Debit) };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Service().LetterAsync(lines, March, CancellationToken.None));

        Assert.Contains(LetteringErrors.Field, error.Errors.Keys);
        Assert.Empty(_letterings.Items);
    }

    [Fact]
    public async Task LetterAsync_RefusesLinesOfDifferentAccounts()
    {
        var sale = await _harness.PostAsync(March);
        var lines = new[] { LineOf(sale, _harness.Debit), LineOf(sale, _harness.Credit) };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Service().LetterAsync(lines, March, CancellationToken.None));

        Assert.Contains("same account", error.Errors[LetteringErrors.Field][0], StringComparison.Ordinal);
    }

    [Fact]
    public async Task LetterAsync_RefusesUnknownAndTooFewLines()
    {
        var sale = await _harness.PostAsync(March);

        _ = await Assert.ThrowsAsync<RequestValidationException>(() => Service().LetterAsync([Guid.NewGuid(), Guid.NewGuid()], March, CancellationToken.None));
        _ = await Assert.ThrowsAsync<RequestValidationException>(() => Service().LetterAsync([LineOf(sale, _harness.Debit)], March, CancellationToken.None));
    }

    [Fact]
    public async Task LetterAsync_RefusesLinesOfAnEntryThatIsNotPosted()
    {
        var draft = await _harness.PostAsync(March, status: JournalStatuses.Draft);
        var posted = await _harness.PostAsync(March);
        var lines = new[] { LineOf(draft, _harness.Debit), LineOf(posted, _harness.Credit) };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Service().LetterAsync(lines, March, CancellationToken.None));

        Assert.Contains(LetteringErrors.Field, error.Errors.Keys);
    }

    [Fact]
    public async Task LetterAsync_RejectsMissingLines() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Service().LetterAsync(null!, March, CancellationToken.None));

    [Fact]
    public async Task UnletterAsync_ReleasesTheLinesOfACode()
    {
        _ = await Service().LetterAsync(await CancellingLinesAsync(), March, CancellationToken.None);

        var released = await Service().UnletterAsync("AA", CancellationToken.None);
        var again = await Service().UnletterAsync("AA", CancellationToken.None);

        Assert.Equal((2, 0), (released, again));
        Assert.Empty(_letterings.Items);
    }

    [Fact]
    public async Task ListAsync_GroupsByCodeAndFiltersByAccount()
    {
        _ = await Service().LetterAsync(await CancellingLinesAsync(), March, CancellationToken.None);

        var all = await Service().ListAsync(accountId: null, CancellationToken.None);
        var mine = await Service().ListAsync(_harness.Debit.Id, CancellationToken.None);
        var other = await Service().ListAsync(Guid.NewGuid(), CancellationToken.None);

        var lettering = Assert.Single(all);
        Assert.Equal(("AA", "2026-03-31", _harness.Debit.Id, 2), (lettering.LetteringCode, lettering.LetteredOn, lettering.AccountId, lettering.LineIds.Count));
        Assert.Single(mine);
        Assert.Empty(other);
    }

    [Fact]
    public async Task UnletterAsync_RejectsAMissingCode() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => Service().UnletterAsync(null!, CancellationToken.None));

    private static Guid LineOf(PostedJournal journal, LedgerAccount account) => journal.Lines.Single(l => l.AccountId == account.Id).Id;

    private JournalLetteringService Service() => new(_letterings, _harness.Lines, _harness.Entries);

    private async Task<Guid[]> CancellingLinesAsync()
    {
        var sale = await _harness.PostAsync(March);
        var period = _harness.Ledger.FiscalPeriods.Items.First(p => p.StartDate <= March && p.EndDate >= March);
        var settlement = await _harness.Posting.CreateAndPostAsync(
            new JournalPostingRequest
            {
                FiscalPeriodId = period.Id,
                PostingDate = March,
                Description = "Settlement",
                Lines =
                [
                    new JournalPostingLine { AccountId = _harness.Credit.Id, DebitAmount = 100m },
                    new JournalPostingLine { AccountId = _harness.Debit.Id, CreditAmount = 100m },
                ],
            },
            _harness.Ledger.UserId,
            CancellationToken.None);
        return [LineOf(sale, _harness.Debit), LineOf(settlement, _harness.Debit)];
    }
}
