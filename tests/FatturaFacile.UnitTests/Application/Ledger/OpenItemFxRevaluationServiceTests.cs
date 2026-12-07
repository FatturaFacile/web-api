// <copyright file="OpenItemFxRevaluationServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class OpenItemFxRevaluationServiceTests
{
    private static readonly DateOnly YearEnd = new(2026, 12, 31);

    private readonly FxRevaluationHarness _harness = new();

    [Fact]
    public async Task RevalueAsync_AReceivableThatLostValueIsWrittenDownAgainstTheLossAccount()
    {
        _harness.AddDefaults();
        _harness.AddRate("USD", 1.25m, YearEnd);
        _ = await _harness.PostReceivableAsync(1000m, 0.9m);

        var revaluation = Assert.Single(await Revalue());

        Assert.Equal((1.25m, 1000m, 900m, 800m, -100m, 1), (revaluation.ClosingRate, revaluation.OpenAmount, revaluation.BookValue, revaluation.RevaluedValue, revaluation.Difference, revaluation.OpenItems));
        Assert.Equal((FxRevaluationSides.Receivable, "USD", _harness.Receivable.Id), (revaluation.Side, revaluation.Currency, revaluation.AccountId));
        Assert.Equal((new DateOnly(2027, 1, 1), false, UnrealisedGainTreatments.Recognise), (revaluation.ReversalDate, revaluation.ImparityDeferred, revaluation.TreatmentApplied));
        var posted = EntryOf(revaluation);
        Assert.Equal((JournalTypes.Adjusting, JournalTypes.FxRevaluationSource, revaluation.Id), (posted.Entry.JournalType, posted.Entry.SourceDocumentType, posted.Entry.SourceDocumentId));
        Assert.Equal((YearEnd, new DateOnly(2027, 1, 1)), (posted.Entry.PostingDate, posted.Entry.AutoReverseOn));
        Assert.Equal("FX revaluation of open receivables in USD at 2026-12-31 (rate 1.25)", posted.Entry.Description);
        Assert.Equal((_harness.Loss.Id, 100m), (posted.Lines.Single(l => l.DebitAmount > 0m).AccountId, posted.Lines.Single(l => l.DebitAmount > 0m).DebitAmount));
        Assert.Equal((_harness.Receivable.Id, 100m), (posted.Lines.Single(l => l.CreditAmount > 0m).AccountId, posted.Lines.Single(l => l.CreditAmount > 0m).CreditAmount));
    }

    [Fact]
    public async Task RevalueAsync_AReceivableThatGainedValueIsRecognisedForAnItalianTenant()
    {
        _harness.AddDefaults();
        _harness.AddRate("USD", 1m, YearEnd);
        _ = await _harness.PostReceivableAsync(1000m, 0.9m);

        var revaluation = Assert.Single(await Revalue());

        var posted = EntryOf(revaluation);
        Assert.Equal((100m, false, UnrealisedGainTreatments.Recognise), (revaluation.Difference, revaluation.ImparityDeferred, revaluation.TreatmentApplied));
        Assert.Equal(_harness.Receivable.Id, posted.Lines.Single(l => l.DebitAmount > 0m).AccountId);
        Assert.Equal(_harness.Gain.Id, posted.Lines.Single(l => l.CreditAmount > 0m).AccountId);
    }

    [Fact]
    public async Task RevalueAsync_APayableThatLostValueIsAGainAndOneThatGainedValueIsALoss()
    {
        _harness.AddDefaults();
        _harness.AddRate("USD", 1.25m, YearEnd);
        _harness.AddRate("GBP", 1m, YearEnd);
        _ = await _harness.PostPayableAsync(1000m, 0.9m);
        _ = await _harness.PostPayableAsync(1000m, 0.9m, currency: "GBP");

        var revaluations = await Revalue();

        var down = EntryOf(revaluations.Single(r => string.Equals(r.Currency, "USD", StringComparison.Ordinal)));
        Assert.Equal((_harness.Payable.Id, _harness.Gain.Id), (down.Lines.Single(l => l.DebitAmount > 0m).AccountId, down.Lines.Single(l => l.CreditAmount > 0m).AccountId));
        var up = EntryOf(revaluations.Single(r => string.Equals(r.Currency, "GBP", StringComparison.Ordinal)));
        Assert.Equal((_harness.Loss.Id, _harness.Payable.Id), (up.Lines.Single(l => l.DebitAmount > 0m).AccountId, up.Lines.Single(l => l.CreditAmount > 0m).AccountId));
    }

    [Fact]
    public async Task RevalueAsync_ASwissTenantHoldsTheGainBackOnTheProvisionAccount()
    {
        _harness.AddDefaults();
        var provision = _harness.Ledger.AddAccount("2900", type: LedgerAccountTypes.Liability);
        _harness.Ledger.DefaultPostings.Items.Add(new DefaultPostingAccount(PostingAccountRoles.FxUnrealisedGainProvision, provision.Id));
        _ = _harness.UseCountry("CH");
        _harness.AddRate("USD", 1m, YearEnd);
        _ = await _harness.PostReceivableAsync(1000m, 0.9m);

        var revaluation = Assert.Single(await Revalue());

        var posted = EntryOf(revaluation);
        Assert.Equal((true, UnrealisedGainTreatments.Provision), (revaluation.ImparityDeferred, revaluation.TreatmentApplied));
        Assert.Equal(provision.Id, posted.Lines.Single(l => l.CreditAmount > 0m).AccountId);
    }

    [Fact]
    public async Task RevalueAsync_AGainThatCannotBeProvisionedIsSuppressed()
    {
        _harness.AddDefaults();
        _ = _harness.UseCountry("CH");
        _harness.AddRate("USD", 1m, YearEnd);
        _ = await _harness.PostReceivableAsync(1000m, 0.9m);
        var before = _harness.Journals.Entries.Items.Count;

        var revaluation = Assert.Single(await Revalue());

        Assert.Null(revaluation.JournalEntryId);
        Assert.Equal((true, UnrealisedGainTreatments.Suppress), (revaluation.ImparityDeferred, revaluation.TreatmentApplied));
        Assert.Equal(before, _harness.Journals.Entries.Items.Count);
    }

    [Fact]
    public async Task RevalueAsync_AStoredSuppressTreatmentSuppressesTheGain()
    {
        _harness.AddDefaults();
        var setting = new LedgerSetting();
        setting.SetGainTreatment(UnrealisedGainTreatments.Suppress);
        _harness.Ledger.LedgerSettings.Items.Add(setting);
        _harness.AddRate("USD", 1m, YearEnd);
        _ = await _harness.PostReceivableAsync(1000m, 0.9m);

        var revaluation = Assert.Single(await Revalue());

        Assert.Null(revaluation.JournalEntryId);
        Assert.Equal(UnrealisedGainTreatments.Suppress, revaluation.TreatmentApplied);
    }

    [Fact]
    public async Task RevalueAsync_ALossIsAlwaysRecognisedEvenForASwissTenant()
    {
        _harness.AddDefaults();
        _ = _harness.UseCountry("CH");
        _harness.AddRate("USD", 1.25m, YearEnd);
        _ = await _harness.PostReceivableAsync(1000m, 0.9m);

        var revaluation = Assert.Single(await Revalue());

        Assert.NotNull(revaluation.JournalEntryId);
        Assert.Equal(UnrealisedGainTreatments.Recognise, revaluation.TreatmentApplied);
    }

    [Fact]
    public async Task RevalueAsync_AnItemWithoutADifferencePostsNothing()
    {
        _harness.AddRate("USD", 2m, YearEnd);
        _ = await _harness.PostReceivableAsync(1000m, 0.5m);
        var before = _harness.Journals.Entries.Items.Count;

        var revaluation = Assert.Single(await Revalue());

        Assert.Equal((500m, 500m, 0m), (revaluation.BookValue, revaluation.RevaluedValue, revaluation.Difference));
        Assert.Null(revaluation.JournalEntryId);
        Assert.Equal(before, _harness.Journals.Entries.Items.Count);
    }

    [Fact]
    public async Task RevalueAsync_ARepeatedRunReturnsTheStoredRevaluation()
    {
        _harness.AddDefaults();
        _harness.AddRate("USD", 1.25m, YearEnd);
        _ = await _harness.PostReceivableAsync(1000m, 0.9m);
        var first = Assert.Single(await Revalue());

        var second = Assert.Single(await Revalue());

        Assert.Same(first, second);
        Assert.Single(_harness.Revaluations.Added);
    }

    [Fact]
    public async Task RevalueAsync_UsesTheLatestRateOnOrBeforeTheDate()
    {
        _harness.AddDefaults();
        _harness.AddRate("USD", 1.1m, new DateOnly(2026, 6, 30));
        _harness.AddRate("USD", 1.25m, new DateOnly(2026, 12, 30));
        _harness.AddRate("USD", 1.5m, new DateOnly(2027, 1, 31));
        _ = await _harness.PostReceivableAsync(1000m, 0.9m);

        Assert.Equal(1.25m, Assert.Single(await Revalue()).ClosingRate);
    }

    [Fact]
    public async Task RevalueAsync_CanBeLimitedToOneCurrency()
    {
        _harness.AddDefaults();
        _harness.AddRate("USD", 1.25m, YearEnd);
        _harness.AddRate("GBP", 1.25m, YearEnd);
        _ = await _harness.PostReceivableAsync(1000m, 0.9m);
        _ = await _harness.PostReceivableAsync(1000m, 0.9m, currency: "GBP");

        var only = await _harness.Service.RevalueAsync(YearEnd, "gbp", CancellationToken.None);

        Assert.Equal("GBP", Assert.Single(only).Currency);
        Assert.Equal(2, (await Revalue()).Count);
    }

    [Fact]
    public async Task RevalueAsync_RefusesWhenThereIsNothingToRevalue()
    {
        var error = await Assert.ThrowsAsync<RequestValidationException>(Revalue);

        Assert.Equal("No open receivable or payable in a foreign currency to revalue at 2026-12-31.", error.Errors[JournalErrors.LedgerField][0]);
    }

    [Fact]
    public async Task RevalueAsync_RefusesWhenThereIsNoRateOnOrBeforeTheDate()
    {
        _harness.AddRate("USD", 1.25m, YearEnd.AddDays(1));
        _ = await _harness.PostReceivableAsync(1000m, 0.9m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(Revalue);

        Assert.Equal("No EUR/USD exchange rate on or before 2026-12-31: synchronise the exchange rates first.", error.Errors[JournalErrors.LedgerField][0]);
        Assert.Empty(_harness.Revaluations.Added);
    }

    [Fact]
    public async Task RevalueAsync_RefusesALossWithoutAnAccountForIt()
    {
        _harness.AddRate("USD", 1.25m, YearEnd);
        _ = await _harness.PostReceivableAsync(1000m, 0.9m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(Revalue);

        Assert.Contains(JournalErrors.LedgerField, error.Errors.Keys);
    }

    private Task<IReadOnlyList<FxRevaluation>> Revalue() => _harness.Service.RevalueAsync(YearEnd, foreignCurrency: null, CancellationToken.None);

    private PostedJournal EntryOf(FxRevaluation revaluation)
    {
        var entry = _harness.Journals.Entries.Items.Single(e => e.Id == revaluation.JournalEntryId);
        return new PostedJournal(entry, [.. _harness.Journals.Lines.Items.Where(l => l.JournalEntryId == entry.Id)]);
    }
}
