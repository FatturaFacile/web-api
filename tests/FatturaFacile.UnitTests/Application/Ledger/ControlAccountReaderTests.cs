// <copyright file="ControlAccountReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ControlAccountReaderTests
{
    private static readonly DateOnly March = new(2026, 3, 31);
    private static readonly DateOnly YearEnd = new(2026, 12, 31);

    private readonly FxRevaluationHarness _harness = new();

    [Fact]
    public async Task PostedBalanceAsync_SumsTheDebitsAndTheCreditsOfAnAccount()
    {
        _ = await _harness.Journals.PostAsync(March, 100m);
        _ = await _harness.Journals.PostAsync(March, 50m);

        var debit = await _harness.Control.PostedBalanceAsync(_harness.Journals.Debit.Id, withoutFxRevaluations: false, CancellationToken.None);
        var credit = await _harness.Control.PostedBalanceAsync(_harness.Journals.Credit.Id, withoutFxRevaluations: false, CancellationToken.None);

        Assert.Equal((150m, 0m), debit);
        Assert.Equal((0m, 150m), credit);
    }

    [Fact]
    public async Task PostedBalanceAsync_DraftsAreNotPosted()
    {
        _ = await _harness.Journals.PostAsync(March, 100m);
        _ = await _harness.Journals.PostAsync(March, 70m, JournalStatuses.Draft);

        var balance = await _harness.Control.PostedBalanceAsync(_harness.Journals.Debit.Id, withoutFxRevaluations: false, CancellationToken.None);

        Assert.Equal((100m, 0m), balance);
    }

    [Fact]
    public async Task PostedBalanceAsync_ForeignLinesCountInTheAccountingCurrency()
    {
        _ = await _harness.PostReceivableAsync(1000m, 0.9m);

        var balance = await _harness.Control.PostedBalanceAsync(_harness.Receivable.Id, withoutFxRevaluations: false, CancellationToken.None);

        Assert.Equal((900m, 0m), balance);
    }

    [Fact]
    public async Task PostedBalanceAsync_CanLeaveTheRevaluationEntriesOut()
    {
        _harness.AddDefaults();
        _harness.AddRate("USD", 1.25m, YearEnd);
        _ = await _harness.PostReceivableAsync(1000m, 0.9m);
        _ = await _harness.Service.RevalueAsync(YearEnd, foreignCurrency: null, CancellationToken.None);

        var withRevaluation = await _harness.Control.PostedBalanceAsync(_harness.Receivable.Id, withoutFxRevaluations: false, CancellationToken.None);
        var without = await _harness.Control.PostedBalanceAsync(_harness.Receivable.Id, withoutFxRevaluations: true, CancellationToken.None);

        Assert.Equal((900m, 100m), withRevaluation);
        Assert.Equal((900m, 0m), without);
    }

    [Fact]
    public async Task OpenCustomerItemsAsync_ConvertsTheForeignItemsAtTheirBookRate()
    {
        _ = await _harness.PostReceivableAsync(1000m, 0.9m);
        _ = await _harness.PostReceivableAsync(1000m, 1m, currency: "EUR");
        _ = await _harness.PostReceivableAsync(500m, 0.9m);
        _harness.Ledger.CustomerItems.Items[2].Settle(0m, SubledgerStatuses.Settled);
        var posted = await _harness.PostReceivableAsync(10m, 1m);
        var orphan = new CustomerSubledgerItem(Guid.NewGuid(), posted.Entry.Id, March, YearEnd, 50m);
        orphan.UseCurrency("USD");
        _harness.Ledger.CustomerItems.Items.Add(orphan);

        var total = await _harness.Control.OpenCustomerItemsAsync(CancellationToken.None);

        Assert.Equal(900m + 1000m + 10m + 50m, total);
    }

    [Fact]
    public async Task OpenSupplierItemsAsync_ConvertsTheForeignItemsAndSkipsTheSettledOnes()
    {
        _ = await _harness.PostPayableAsync(200m, 0.5m);
        _ = await _harness.PostPayableAsync(300m, 0.5m);
        _harness.Ledger.SupplierItems.Items[1].Settle(0m, SubledgerStatuses.Settled);
        _harness.Ledger.SupplierItems.Items[0].Settle(150m, SubledgerStatuses.Partial);

        var total = await _harness.Control.OpenSupplierItemsAsync(CancellationToken.None);

        Assert.Equal(75m, total);
    }

    [Fact]
    public async Task OpenItemsAsync_WithoutItemsAreZero()
    {
        Assert.Equal(0m, await _harness.Control.OpenCustomerItemsAsync(CancellationToken.None));
        Assert.Equal(0m, await _harness.Control.OpenSupplierItemsAsync(CancellationToken.None));
    }
}
