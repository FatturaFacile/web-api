// <copyright file="FxOpenItemReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class FxOpenItemReaderTests
{
    private static readonly DateOnly YearEnd = new(2026, 12, 31);

    private readonly FxRevaluationHarness _harness = new();

    [Fact]
    public async Task ReadGroupsAsync_GroupsTheOpenItemsOfAnAccountAndACurrencyAtTheirBookRate()
    {
        _ = await _harness.PostReceivableAsync(1000m, 0.9m);
        _ = await _harness.PostReceivableAsync(500m, 0.8m);

        var group = Assert.Single(await _harness.Reader.ReadGroupsAsync("EUR", YearEnd, currency: null, CancellationToken.None));

        Assert.Equal((FxRevaluationSides.Receivable, "USD", _harness.Receivable.Id), (group.Side, group.Currency, group.AccountId));
        Assert.Equal((1500m, 1300m, 2), (group.Open, group.Book, group.Items));
    }

    [Fact]
    public async Task ReadGroupsAsync_ReadsTheReceivablesAndThePayablesApart()
    {
        _ = await _harness.PostReceivableAsync(1000m, 0.9m);
        _ = await _harness.PostPayableAsync(200m, 0.5m);

        var groups = await _harness.Reader.ReadGroupsAsync("EUR", YearEnd, currency: null, CancellationToken.None);

        Assert.Equal([FxRevaluationSides.Receivable, FxRevaluationSides.Payable], groups.Select(g => g.Side));
        Assert.Equal((200m, 100m), (groups[1].Open, groups[1].Book));
        Assert.Equal(_harness.Payable.Id, groups[1].AccountId);
    }

    [Fact]
    public async Task ReadGroupsAsync_IgnoresItemsPostedAfterTheDate()
    {
        _ = await _harness.PostReceivableAsync(1000m, 0.9m, date: new DateOnly(2026, 3, 15));

        Assert.Empty(await _harness.Reader.ReadGroupsAsync("EUR", new DateOnly(2026, 3, 14), currency: null, CancellationToken.None));
        Assert.Single(await _harness.Reader.ReadGroupsAsync("EUR", new DateOnly(2026, 3, 15), currency: null, CancellationToken.None));
    }

    [Fact]
    public async Task ReadGroupsAsync_ASettledItemAndAnItemWithNothingOpenAreIgnored()
    {
        _ = await _harness.PostReceivableAsync(1000m, 0.9m);
        _ = await _harness.PostReceivableAsync(500m, 0.9m);
        _ = await _harness.PostReceivableAsync(300m, 0.9m);
        _harness.Ledger.CustomerItems.Items[0].Settle(0m, SubledgerStatuses.Settled);
        _harness.Ledger.CustomerItems.Items[1].Settle(0m, SubledgerStatuses.Open);

        var group = Assert.Single(await _harness.Reader.ReadGroupsAsync("EUR", YearEnd, currency: null, CancellationToken.None));

        Assert.Equal((300m, 270m, 1), (group.Open, group.Book, group.Items));
    }

    [Fact]
    public async Task ReadGroupsAsync_APartlySettledItemCountsForWhatIsStillOpen()
    {
        _ = await _harness.PostReceivableAsync(1000m, 0.9m);
        _harness.Ledger.CustomerItems.Items[0].Settle(400m, SubledgerStatuses.Partial);

        var group = Assert.Single(await _harness.Reader.ReadGroupsAsync("EUR", YearEnd, currency: null, CancellationToken.None));

        Assert.Equal((400m, 360m), (group.Open, group.Book));
    }

    [Fact]
    public async Task ReadGroupsAsync_ItemsInTheAccountingCurrencyAreNotRevalued()
    {
        _ = await _harness.PostReceivableAsync(1000m, 1m, currency: "EUR");
        _ = await _harness.PostReceivableAsync(1000m, 0.9m);

        var group = Assert.Single(await _harness.Reader.ReadGroupsAsync("eur", YearEnd, currency: null, CancellationToken.None));

        Assert.Equal("USD", group.Currency);
    }

    [Theory]
    [InlineData(null, 2)]
    [InlineData("", 2)]
    [InlineData("usd", 1)]
    [InlineData("GBP", 1)]
    [InlineData("CHF", 0)]
    public async Task ReadGroupsAsync_CanBeLimitedToOneCurrency(string? currency, int expected)
    {
        _ = await _harness.PostReceivableAsync(1000m, 0.9m);
        _ = await _harness.PostReceivableAsync(1000m, 1.2m, currency: "GBP");

        Assert.Equal(expected, (await _harness.Reader.ReadGroupsAsync("EUR", YearEnd, currency, CancellationToken.None)).Count);
    }

    [Fact]
    public async Task ReadGroupsAsync_AnItemWhoseOpeningLineIsNotFoundIsSkipped()
    {
        var posted = await _harness.PostReceivableAsync(1000m, 0.9m);
        var stranger = new CustomerSubledgerItem(Guid.NewGuid(), posted.Entry.Id, posted.Entry.PostingDate, YearEnd, 100m);
        stranger.UseCurrency("USD");
        var orphan = new CustomerSubledgerItem(Guid.NewGuid(), Guid.NewGuid(), posted.Entry.PostingDate, YearEnd, 100m);
        orphan.UseCurrency("USD");
        _harness.Ledger.CustomerItems.Items.Add(stranger);
        _harness.Ledger.CustomerItems.Items.Add(orphan);

        var group = Assert.Single(await _harness.Reader.ReadGroupsAsync("EUR", YearEnd, currency: null, CancellationToken.None));

        Assert.Equal(1, group.Items);
    }

    [Fact]
    public async Task ReadGroupsAsync_RejectsANullAccountingCurrency() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Reader.ReadGroupsAsync(null!, YearEnd, currency: null, CancellationToken.None));
}
