// <copyright file="RfqAwardOutcomeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RfqAwardOutcomeTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private Supplier _winner = null!;
    private Supplier _loser = null!;
    private Supplier _decliner = null!;
    private Rfq _rfq = null!;

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task SettleAsync_AwardsTheWinnerInFullAndRegretsTheLoser()
    {
        await SeedAsync();
        var winners = Winners((_winner, 2));

        var notices = await Outcome().SettleAsync(_rfq, winners, Numbers((_winner, "PO-7")), isSplit: false, lineCount: 2, CancellationToken.None);

        Assert.Equal(InvitationStatuses.AwardedFull, StatusOf(_winner));
        Assert.Equal(InvitationStatuses.NotAwarded, StatusOf(_loser));
        Assert.Equal(_harness.Now, _harness.InvitationOf(_winner).NotifiedOutcomeAt);
        Assert.Equal(_harness.Now, _harness.InvitationOf(_loser).NotifiedOutcomeAt);
        Assert.Equal(2, notices.Count);
        var award = notices.Single(n => n.Kind == RfqNoticeKind.Awarded);
        var regret = notices.Single(n => n.Kind == RfqNoticeKind.Regret);
        Assert.Equal((_winner.Id, false), (award.SupplierId, award.IsPartialAward));
        Assert.Equal(["PO-7"], award.PurchaseOrderNumbers);
        Assert.Equal((_loser.Id, false), (regret.SupplierId, regret.IsPartialAward));
        Assert.Empty(regret.PurchaseOrderNumbers);
    }

    [Fact]
    public async Task SettleAsync_LeavesADecliningSupplierAloneAndSendsItNothing()
    {
        await SeedAsync();

        var notices = await Outcome().SettleAsync(_rfq, Winners((_winner, 1)), Numbers(), isSplit: false, lineCount: 1, CancellationToken.None);

        Assert.Equal(InvitationStatuses.Declined, StatusOf(_decliner));
        Assert.Null(_harness.InvitationOf(_decliner).NotifiedOutcomeAt);
        Assert.DoesNotContain(notices, n => n.SupplierId == _decliner.Id);
    }

    [Theory]
    [InlineData(false, 1, 2, InvitationStatuses.AwardedFull)]
    [InlineData(true, 1, 2, InvitationStatuses.AwardedPartial)]
    [InlineData(true, 2, 2, InvitationStatuses.AwardedFull)]
    public async Task SettleAsync_CallsAnAwardPartialOnlyWhenTheAwardIsSplitAndTheWinnerDoesNotTakeEverything(bool isSplit, int won, int lineCount, string expected)
    {
        await SeedAsync();

        var notices = await Outcome().SettleAsync(_rfq, Winners((_winner, won)), Numbers((_winner, "PO-1")), isSplit, lineCount, CancellationToken.None);

        Assert.Equal(expected, StatusOf(_winner));
        Assert.Equal(string.Equals(expected, InvitationStatuses.AwardedPartial, StringComparison.Ordinal), notices.Single(n => n.Kind == RfqNoticeKind.Awarded).IsPartialAward);
    }

    [Fact]
    public async Task SettleAsync_CallsASplitBetweenSeveralWinnersPartialEvenWhenEachTakesEveryLine()
    {
        await SeedAsync();
        var winners = Winners((_winner, 2), (_loser, 2));

        var notices = await Outcome().SettleAsync(_rfq, winners, Numbers((_winner, "PO-1"), (_loser, "PO-2")), isSplit: true, lineCount: 2, CancellationToken.None);

        Assert.Equal(InvitationStatuses.AwardedPartial, StatusOf(_winner));
        Assert.Equal(InvitationStatuses.AwardedPartial, StatusOf(_loser));
        Assert.All(notices.Where(n => n.Kind == RfqNoticeKind.Awarded), n => Assert.True(n.IsPartialAward));
        Assert.Equal(2, notices.Count(n => n.Kind == RfqNoticeKind.Awarded));
    }

    [Fact]
    public async Task SettleAsync_SendsNoOrderNumbersToAWinnerWithoutOrders()
    {
        await SeedAsync();

        var notices = await Outcome().SettleAsync(_rfq, Winners((_winner, 1)), Numbers(), isSplit: false, lineCount: 1, CancellationToken.None);

        Assert.Empty(notices.Single(n => n.Kind == RfqNoticeKind.Awarded).PurchaseOrderNumbers);
    }

    [Fact]
    public async Task SettleAsync_SettlesTheInvitationOfASupplierThatNoLongerExistsButSendsNoNotice()
    {
        await SeedAsync();
        _ = _harness.Repository<Supplier>().Items.Remove(_loser);

        var notices = await Outcome().SettleAsync(_rfq, Winners((_winner, 1)), Numbers(), isSplit: false, lineCount: 1, CancellationToken.None);

        Assert.Equal(InvitationStatuses.NotAwarded, StatusOf(_loser));
        Assert.DoesNotContain(notices, n => n.SupplierId == _loser.Id);
        Assert.Single(notices);
    }

    [Fact]
    public async Task SettleAsync_RejectsMissingArguments()
    {
        await SeedAsync();
        var winners = Winners();
        var numbers = Numbers();

        await Assert.ThrowsAsync<ArgumentNullException>(() => Outcome().SettleAsync(null!, winners, numbers, false, 1, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Outcome().SettleAsync(_rfq, null!, numbers, false, 1, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Outcome().SettleAsync(_rfq, winners, null!, false, 1, CancellationToken.None));
    }

    private static Dictionary<Guid, IReadOnlyList<string>> Numbers(params (Supplier Supplier, string Number)[] orders) =>
        orders.ToDictionary(o => o.Supplier.Id, o => (IReadOnlyList<string>)[o.Number]);

    private static Dictionary<Guid, IReadOnlyList<AwardedItem>> Winners(params (Supplier Supplier, int Items)[] entries) =>
        entries.ToDictionary(w => w.Supplier.Id, w => (IReadOnlyList<AwardedItem>)[.. Enumerable.Range(0, w.Items).Select(_ => Item(w.Supplier))]);

    private static AwardedItem Item(Supplier supplier)
    {
        var rfqId = Guid.NewGuid();
        var bid = new RfqBid(rfqId, supplier.Id, Guid.NewGuid());
        return new AwardedItem(new RfqLine(rfqId, 1, "Line", 1m), bid, new RfqBidLine(bid.Id, Guid.NewGuid(), isNoBid: false, 1m, 1m, 0m));
    }

    private string StatusOf(Supplier supplier) => _harness.InvitationOf(supplier).Status;

    private RfqAwardOutcome Outcome() => _harness.Service<RfqAwardOutcome>();

    private async Task SeedAsync()
    {
        _winner = _harness.AddOrderableSupplier("SUP-1");
        _loser = _harness.AddOrderableSupplier("SUP-2");
        _decliner = _harness.AddOrderableSupplier("SUP-3");
        _rfq = await _harness.PublishRfqAsync(_winner, _loser, _decliner);
        _harness.InvitationOf(_decliner).Decline("busy", _harness.Now);
    }
}
