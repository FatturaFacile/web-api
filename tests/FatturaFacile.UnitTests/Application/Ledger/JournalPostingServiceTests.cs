// <copyright file="JournalPostingServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class JournalPostingServiceTests
{
    private static readonly DateOnly March = new(2026, 3, 31);

    private readonly JournalHarness _harness = new();

    [Fact]
    public void ValidateBalance_NullLines_Throws() =>
        Assert.Throws<ArgumentNullException>(() => JournalPostingService.ValidateBalance(null!));

    [Theory]
    [InlineData(100, 100, true)]
    [InlineData(100, 99.99, false)]
    [InlineData(0, 0, false)]
    [InlineData(-5, -5, false)]
    public void ValidateBalance_ChecksASingleCurrency(double debit, double credit, bool expected) =>
        Assert.Equal(expected, JournalPostingService.ValidateBalance([new(Math.Round((decimal)debit, 8, MidpointRounding.ToEven), 0m, null, null), new(0m, Math.Round((decimal)credit, 8, MidpointRounding.ToEven), null, null)]));

    [Fact]
    public void ValidateBalance_NoLines_IsNotBalanced() =>
        Assert.False(JournalPostingService.ValidateBalance([]));

    [Fact]
    public void ValidateBalance_ConvertsSeveralCurrenciesAtTheirRates()
    {
        Assert.True(JournalPostingService.ValidateBalance([new(100m, 0m, 0.9m, "USD"), new(0m, 90m, 1m, "EUR")]));
        Assert.True(JournalPostingService.ValidateBalance([new(100m, 0m, 0.9m, "USD"), new(0m, 90.01m, null, "EUR")]));
        Assert.False(JournalPostingService.ValidateBalance([new(100m, 0m, 0.9m, "USD"), new(0m, 91m, 1m, "EUR")]));
    }

    [Fact]
    public void NewEntryNumber_UsesTheDateOfTheNow() =>
        Assert.Matches("^JE-20260331-[0-9A-F]{6}$", JournalPostingService.NewEntryNumber(new DateTime(2026, 3, 31, 10, 0, 0, DateTimeKind.Utc)));

    [Fact]
    public async Task CreateAndPostAsync_PostsAndNumbersTheJournal()
    {
        var posted = await _harness.PostAsync(March, 120m);

        var entry = posted.Entry;
        Assert.Equal((JournalStatuses.Posted, 1, _harness.Year.Id, 120m), (entry.Status, entry.JournalNumber, entry.FiscalYearId, entry.TotalAmount));
        Assert.Equal(_harness.Ledger.UserId, entry.PostedBy);
        Assert.Equal(_harness.Ledger.Now, entry.PostedAt);
        Assert.Equal(new[] { 1, 2 }, posted.Lines.Select(l => l.LineNumber));
        Assert.Equal((120m, 0m), (posted.Lines[0].FunctionalDebit, posted.Lines[0].FunctionalCredit));
        Assert.Equal("EUR", posted.Lines[0].Currency);
        Assert.Equal(1m, posted.Lines[0].ExchangeRate);
        Assert.Single(_harness.Entries.Added);
        Assert.Equal(2, _harness.Lines.Added.Count);
    }

    [Fact]
    public async Task CreateAndPostAsync_NumbersTheJournalsOfAYearInSequence()
    {
        var first = await _harness.PostAsync(March);
        var second = await _harness.PostAsync(new DateOnly(2026, 4, 2));

        Assert.Equal((1, 2), (first.Entry.JournalNumber, second.Entry.JournalNumber));
        Assert.Single(_harness.Sequences.Items);
    }

    [Fact]
    public async Task CreateAndPostAsync_KeepsADraftWithoutNumber()
    {
        var posted = await _harness.PostAsync(March, status: JournalStatuses.Draft);

        Assert.Equal(JournalStatuses.Draft, posted.Entry.Status);
        Assert.Null(posted.Entry.JournalNumber);
        Assert.Null(posted.Entry.PostedAt);
        Assert.Empty(_harness.Sequences.Items);
    }

    [Fact]
    public async Task CreateAndPostAsync_DefaultsTheDescriptionTheDocumentDateAndTheEntryNumber()
    {
        var request = _harness.Request(March) with { Description = " ", EntryNumber = "MAN-1", DocumentDate = null };

        var posted = await _harness.Posting.CreateAndPostAsync(request, actor: null, CancellationToken.None);

        Assert.Equal(("Journal Entry", "MAN-1", March), (posted.Entry.Description, posted.Entry.EntryNumber, posted.Entry.DocumentDate));
    }

    [Fact]
    public async Task CreateAndPostAsync_WithoutAPostingDate_UsesTodayWithinThePeriod()
    {
        var period = _harness.Ledger.FiscalPeriods.Items.First(p => p.PeriodNumber == 12);
        var request = _harness.Request(March) with { FiscalPeriodId = period.Id, PostingDate = null };

        var posted = await _harness.Posting.CreateAndPostAsync(request, _harness.Ledger.UserId, CancellationToken.None);

        Assert.Equal(period.EndDate, posted.Entry.PostingDate);
    }

    [Fact]
    public async Task CreateAndPostAsync_WithoutAPostingDateBeforeThePeriod_UsesItsFirstDay()
    {
        _harness.Ledger.Now = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var period = _harness.Ledger.FiscalPeriods.Items.First(p => p.PeriodNumber == 3);

        var posted = await _harness.Posting.CreateAndPostAsync(_harness.Request(March) with { FiscalPeriodId = period.Id, PostingDate = null }, actor: null, CancellationToken.None);

        Assert.Equal(period.StartDate, posted.Entry.PostingDate);
    }

    [Fact]
    public async Task CreateAndPostAsync_KeepsTheSourceTheScheduledReversalAndTheLineDetails()
    {
        var source = Guid.NewGuid();
        var partner = Guid.NewGuid();
        var request = _harness.Request(March) with
        {
            SourceDocumentType = "invoice",
            SourceDocumentId = source,
            DocumentNumber = "INV-9",
            AutoReverseOn = March.AddDays(10),
            Lines =
            [
                new JournalPostingLine { AccountId = _harness.Debit.Id, DebitAmount = 50m, PartnerType = "customer", PartnerId = partner, VatTaxAmount = 11m, IsCleared = true },
                new JournalPostingLine { AccountId = _harness.Credit.Id, CreditAmount = 50m, Description = "Revenue" },
            ],
        };

        var posted = await _harness.Posting.CreateAndPostAsync(request, actor: null, CancellationToken.None);

        Assert.Equal(("invoice", source, "INV-9", March.AddDays(10)), (posted.Entry.SourceDocumentType, posted.Entry.SourceDocumentId, posted.Entry.DocumentNumber, posted.Entry.AutoReverseOn));
        Assert.Equal((partner, 11m, true, "Sale"), (posted.Lines[0].PartnerId, posted.Lines[0].VatTaxAmount, posted.Lines[0].IsCleared, posted.Lines[0].Description));
        Assert.Equal("Revenue", posted.Lines[1].Description);
    }

    [Fact]
    public async Task CreateAndPostAsync_OpensACustomerItemForACustomerLine()
    {
        var customer = Guid.NewGuid();
        var request = _harness.Request(March) with
        {
            Lines =
            [
                new JournalPostingLine { AccountId = _harness.Debit.Id, DebitAmount = 80m, PartnerType = "customer", PartnerId = customer },
                new JournalPostingLine { AccountId = _harness.Credit.Id, CreditAmount = 80m },
            ],
        };

        _ = await _harness.Posting.CreateAndPostAsync(request, actor: null, CancellationToken.None);

        var item = Assert.Single(_harness.Ledger.CustomerItems.Items);
        Assert.Equal((customer, 80m, March.AddDays(30)), (item.CustomerId, item.OpenAmount, item.DueDate));
    }

    [Fact]
    public async Task CreateAndPostAsync_ConvertsAForeignCurrencyLineAtItsStatedRate()
    {
        var request = _harness.Request(March) with
        {
            Lines =
            [
                new JournalPostingLine { AccountId = _harness.Debit.Id, DebitAmount = 100m, Currency = "usd", ExchangeRate = 0.9m },
                new JournalPostingLine { AccountId = _harness.Credit.Id, CreditAmount = 90m },
            ],
        };

        var posted = await _harness.Posting.CreateAndPostAsync(request, actor: null, CancellationToken.None);

        Assert.Equal(("USD", 0.9m, 90m, 100m), (posted.Lines[0].Currency, posted.Lines[0].ExchangeRate, posted.Lines[0].FunctionalDebit, posted.Lines[0].DebitAmount));
        Assert.Equal(90m, posted.Entry.TotalAmount);
    }

    [Fact]
    public async Task CreateAndPostAsync_ARoundingResidualWithoutARoundingAccount_IsRefused()
    {
        var request = _harness.Request(March) with
        {
            Lines =
            [
                new JournalPostingLine { AccountId = _harness.Debit.Id, DebitAmount = 100m, Currency = "USD", ExchangeRate = 0.9m },
                new JournalPostingLine { AccountId = _harness.Credit.Id, CreditAmount = 90.01m },
            ],
        };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Posting.CreateAndPostAsync(request, actor: null, CancellationToken.None));

        Assert.Contains(JournalErrors.LedgerField, error.Errors.Keys);
    }

    [Fact]
    public async Task CreateAndPostAsync_ABigResidual_IsRefused()
    {
        var request = _harness.Request(March) with
        {
            Lines =
            [
                new JournalPostingLine { AccountId = _harness.Debit.Id, DebitAmount = 100m, Currency = "USD", ExchangeRate = 0.9m },
                new JournalPostingLine { AccountId = _harness.Credit.Id, CreditAmount = 95m },
            ],
        };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Posting.CreateAndPostAsync(request, actor: null, CancellationToken.None));

        Assert.Contains(JournalErrors.LedgerField, error.Errors.Keys);
    }

    [Fact]
    public async Task CreateAndPostAsync_UnbalancedLines_AreRefusedBeforeAnythingIsAdded()
    {
        var request = _harness.Request(March) with
        {
            Lines =
            [
                new JournalPostingLine { AccountId = _harness.Debit.Id, DebitAmount = 100m },
                new JournalPostingLine { AccountId = _harness.Credit.Id, CreditAmount = 90m },
            ],
        };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Posting.CreateAndPostAsync(request, actor: null, CancellationToken.None));

        Assert.Contains(JournalErrors.LedgerField, error.Errors.Keys);
        Assert.Empty(_harness.Entries.Items);
        Assert.Empty(_harness.Lines.Items);
    }

    [Fact]
    public async Task CreateAndPostAsync_NoLinesAndNegativeAmounts_AreRefused()
    {
        await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Posting.CreateAndPostAsync(_harness.Request(March) with { Lines = [] }, actor: null, CancellationToken.None));
        await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Posting.CreateAndPostAsync(
            _harness.Request(March) with { Lines = [new JournalPostingLine { AccountId = _harness.Debit.Id, DebitAmount = -1m }] },
            actor: null,
            CancellationToken.None));
    }

    [Fact]
    public async Task CreateAndPostAsync_UnknownPeriod_IsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Posting.CreateAndPostAsync(_harness.Request(March) with { FiscalPeriodId = Guid.NewGuid() }, actor: null, CancellationToken.None));

    [Fact]
    public async Task CreateAndPostAsync_ADateOutsideThePeriod_IsRefused()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Posting.CreateAndPostAsync(_harness.Request(March) with { PostingDate = new DateOnly(2026, 5, 1) }, actor: null, CancellationToken.None));

        Assert.Contains(JournalErrors.PeriodField, error.Errors.Keys);
    }

    [Fact]
    public async Task CreateAndPostAsync_ALockedPeriod_IsRefused()
    {
        _harness.Ledger.PeriodLocks.Items.Add(new PeriodLock(_harness.Request(March).FiscalPeriodId, PeriodLockChecker.GeneralLedger, Guid.NewGuid(), _harness.Ledger.Now));

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.PostAsync(March));

        Assert.Contains(JournalErrors.LedgerField, error.Errors.Keys);
    }

    [Fact]
    public async Task CreateAndPostAsync_AnAccountOfAnotherTenant_IsRefused()
    {
        var request = _harness.Request(March) with { Lines = [new JournalPostingLine { AccountId = Guid.NewGuid(), DebitAmount = 5m }, new JournalPostingLine { AccountId = _harness.Credit.Id, CreditAmount = 5m }] };

        await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Posting.CreateAndPostAsync(request, actor: null, CancellationToken.None));
    }

    [Fact]
    public async Task CreateAndPostManyAsync_WritesNothingWhenOneJournalIsRefused()
    {
        var good = _harness.Request(March);
        var bad = _harness.Request(March) with { Lines = [] };

        await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Posting.CreateAndPostManyAsync([good, bad], actor: null, CancellationToken.None));

        Assert.Empty(_harness.Entries.Items);
    }

    [Fact]
    public async Task CreateAndPostManyAsync_WritesEveryBook()
    {
        var written = await _harness.Posting.CreateAndPostManyAsync([_harness.Request(March), _harness.Request(March) with { LedgerType = JournalTypes.TaxLedger }], actor: null, CancellationToken.None);

        Assert.Equal(new[] { "statutory", "tax" }, written.Select(w => w.Entry.LedgerType));
    }

    [Fact]
    public async Task CreateAndPostManyAsync_RefusesAClosingEntryAndNullRequests()
    {
        await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Posting.CreateAndPostManyAsync([_harness.Request(March) with { JournalType = JournalTypes.Closing }], actor: null, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Posting.CreateAndPostManyAsync(null!, actor: null, CancellationToken.None));
    }

    [Fact]
    public async Task PostYearEndClosingAsync_PostsAClosingEntryEvenInALockedPeriod()
    {
        var period = _harness.Ledger.FiscalPeriods.Items.First(p => p.PeriodNumber == 12);
        _harness.Ledger.PeriodLocks.Items.Add(new PeriodLock(period.Id, PeriodLockChecker.GeneralLedger, Guid.NewGuid(), _harness.Ledger.Now));
        var request = _harness.Request(new DateOnly(2026, 12, 31)) with { SourceDocumentType = JournalTypes.YearEndClosingSource };

        var posted = await _harness.Posting.PostYearEndClosingAsync(request, _harness.Ledger.UserId, CancellationToken.None);

        Assert.Equal((JournalTypes.Closing, JournalStatuses.Posted), (posted.Entry.JournalType, posted.Entry.Status));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Posting.PostYearEndClosingAsync(null!, Guid.NewGuid(), CancellationToken.None));
    }

    [Fact]
    public async Task PostDraftAsync_PostsADraftAndNumbersIt()
    {
        var draft = await _harness.PostAsync(March, status: JournalStatuses.Draft);

        var posted = await _harness.Posting.PostDraftAsync(draft.Entry.Id, _harness.Ledger.UserId, CancellationToken.None);

        Assert.Equal((JournalStatuses.Posted, 1), (posted.Entry.Status, posted.Entry.JournalNumber));
        Assert.Equal(2, posted.Lines.Count);
    }

    [Fact]
    public async Task PostDraftAsync_APostedJournalIsReturnedAsItIs()
    {
        var done = await _harness.PostAsync(March);

        var again = await _harness.Posting.PostDraftAsync(done.Entry.Id, actor: null, CancellationToken.None);

        Assert.Same(done.Entry, again.Entry);
        Assert.Equal(1, _harness.Sequences.Items.Single().LastNumber);
    }

    [Fact]
    public async Task PostDraftAsync_Unknown_IsNotFoundAndAReversedJournalIsRefused()
    {
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Posting.PostDraftAsync(Guid.NewGuid(), actor: null, CancellationToken.None));
        var reversed = await _harness.PostAsync(March);
        _ = await _harness.Posting.ReverseAsync(reversed.Entry.Id, March, reason: null, actor: null, CancellationToken.None);

        var error = await Assert.ThrowsAsync<ConflictException>(() => _harness.Posting.PostDraftAsync(reversed.Entry.Id, actor: null, CancellationToken.None));

        Assert.Equal(JournalErrors.PostStatus, error.Code);
    }

    [Fact]
    public async Task PostDraftAsync_ALockedPeriodOrUnbalancedLines_AreRefused()
    {
        var draft = await _harness.PostAsync(March, status: JournalStatuses.Draft);
        var unbalanced = new JournalEntry(draft.Entry.FiscalPeriodId, "JE-X", March, March, "Skewed", "statutory", "standard");
        _harness.Entries.Items.Add(unbalanced);
        _harness.Lines.Items.Add(new JournalLine(unbalanced.Id, March, 1, _harness.Debit.Id, "x", 10m, 0m, "EUR", 1m, 10m, 0m));
        await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Posting.PostDraftAsync(unbalanced.Id, actor: null, CancellationToken.None));
        _harness.Ledger.PeriodLocks.Items.Add(new PeriodLock(draft.Entry.FiscalPeriodId, PeriodLockChecker.GeneralLedger, Guid.NewGuid(), _harness.Ledger.Now));

        await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Posting.PostDraftAsync(draft.Entry.Id, actor: null, CancellationToken.None));
    }

    [Fact]
    public async Task ReverseAsync_PostsAStornoWithSwappedAmountsAndMarksTheOriginal()
    {
        var original = await _harness.PostAsync(March, 75m);

        var reversal = await _harness.Posting.ReverseAsync(original.Entry.Id, new DateOnly(2026, 4, 1), "Wrong customer", _harness.Ledger.UserId, CancellationToken.None);

        Assert.Equal((JournalTypes.Reversing, JournalStatuses.Posted, original.Entry.Id, 75m), (reversal.Entry.JournalType, reversal.Entry.Status, reversal.Entry.ReversalJournalEntryId, reversal.Entry.TotalAmount));
        Assert.Equal("Reversal of " + original.Entry.EntryNumber + ": Wrong customer", reversal.Entry.Description);
        Assert.Equal((0m, 75m), (reversal.Lines[0].DebitAmount, reversal.Lines[0].CreditAmount));
        Assert.Equal((75m, 0m), (reversal.Lines[1].DebitAmount, reversal.Lines[1].CreditAmount));
        Assert.Equal((JournalStatuses.Reversed, reversal.Entry.Id), (original.Entry.Status, original.Entry.ReversalJournalEntryId));
        Assert.Equal(new DateOnly(2026, 4, 1), original.Entry.ReversalDate);
    }

    [Fact]
    public async Task ReverseAsync_RefusesUnknownDraftSettlementAndLockedTargets()
    {
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Posting.ReverseAsync(Guid.NewGuid(), March, reason: null, actor: null, CancellationToken.None));
        var draft = await _harness.PostAsync(March, status: JournalStatuses.Draft);
        Assert.Equal(JournalErrors.ReverseStatus, (await Assert.ThrowsAsync<ConflictException>(() => _harness.Posting.ReverseAsync(draft.Entry.Id, March, reason: null, actor: null, CancellationToken.None))).Code);
        var settlement = await _harness.Posting.CreateAndPostAsync(_harness.Request(March) with { SourceDocumentType = JournalTypes.VatSettlementSource }, actor: null, CancellationToken.None);
        Assert.Equal(JournalErrors.VatSettlementLocked, (await Assert.ThrowsAsync<ConflictException>(() => _harness.Posting.ReverseAsync(settlement.Entry.Id, March, reason: null, actor: null, CancellationToken.None))).Code);
        var original = await _harness.PostAsync(March);
        var april = _harness.Ledger.FiscalPeriods.Items.First(p => p.PeriodNumber == 4);
        _harness.Ledger.PeriodLocks.Items.Add(new PeriodLock(april.Id, PeriodLockChecker.GeneralLedger, Guid.NewGuid(), _harness.Ledger.Now));

        await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Posting.ReverseAsync(original.Entry.Id, new DateOnly(2026, 4, 5), reason: null, actor: null, CancellationToken.None));
        await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Posting.ReverseAsync(original.Entry.Id, new DateOnly(2030, 1, 1), reason: null, actor: null, CancellationToken.None));
    }

    [Fact]
    public async Task ReverseAsync_ClosesTheOpenItemOfACustomerLine()
    {
        var customer = Guid.NewGuid();
        var request = _harness.Request(March) with
        {
            Lines =
            [
                new JournalPostingLine { AccountId = _harness.Debit.Id, DebitAmount = 80m, PartnerType = "customer", PartnerId = customer },
                new JournalPostingLine { AccountId = _harness.Credit.Id, CreditAmount = 80m },
            ],
        };
        var original = await _harness.Posting.CreateAndPostAsync(request, actor: null, CancellationToken.None);

        _ = await _harness.Posting.ReverseAsync(original.Entry.Id, March, reason: null, actor: null, CancellationToken.None);

        Assert.All(_harness.Ledger.CustomerItems.Items.Where(i => i.JournalEntryId == original.Entry.Id), i => Assert.Equal(0m, i.OpenAmount));
    }

    [Fact]
    public async Task LinesOfAsync_ReturnsTheLinesInOrder()
    {
        var posted = await _harness.PostAsync(March);

        var lines = await _harness.Posting.LinesOfAsync(posted.Entry.Id, CancellationToken.None);

        Assert.Equal(new[] { 1, 2 }, lines.Select(l => l.LineNumber));
    }
}
