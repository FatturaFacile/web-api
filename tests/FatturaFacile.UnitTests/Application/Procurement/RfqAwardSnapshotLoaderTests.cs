// <copyright file="RfqAwardSnapshotLoaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RfqAwardSnapshotLoaderTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task LoadAsync_ReadsTheLinesInOrderAndTheEvaluatableBidsWithTheirLines()
    {
        var a = _harness.AddOrderableSupplier("SUP-A");
        var b = _harness.AddOrderableSupplier("SUP-B");
        var c = _harness.AddOrderableSupplier("SUP-C");
        var rfq = await _harness.PublishRfqAsync(a, b, c);
        var first = _harness.Repository<RfqLine>().Items.Single();
        var second = _harness.AddRfqLine(rfq);
        var submitted = _harness.AddBid(rfq, a, InvitationStatuses.BidSubmittedStatus, new RfqQuote(first, 90m, 5), new RfqQuote(second, 20m, 5));
        var revised = _harness.AddBid(rfq, b, InvitationStatuses.BidRevised, new RfqQuote(first, 95m, 6));
        _ = _harness.AddBid(rfq, c, InvitationStatuses.BidDraft, new RfqQuote(first, 80m, 3));

        var snapshot = await Loader().LoadAsync(rfq.Id, CancellationToken.None);

        Assert.Equal([first.Id, second.Id], snapshot.Lines.Select(l => l.Id));
        Assert.Equal(new[] { submitted.Id, revised.Id }.Order(), snapshot.Bids.Select(x => x.Id).Order());
        Assert.Equal(2, snapshot.BidLines[submitted.Id].Count);
        Assert.Single(snapshot.BidLines[revised.Id]);
        Assert.Equal(2, snapshot.BidLines.Count);
    }

    [Fact]
    public async Task LoadAsync_IgnoresTheLinesAndBidsOfOtherRfqs()
    {
        var a = _harness.AddOrderableSupplier("SUP-A");
        var rfq = await _harness.PublishRfqAsync(a);
        var line = _harness.Repository<RfqLine>().Items.Single();
        _ = _harness.AddBid(rfq, a, InvitationStatuses.BidSubmittedStatus, new RfqQuote(line, 90m, 5));

        var snapshot = await Loader().LoadAsync(Guid.NewGuid(), CancellationToken.None);

        Assert.Empty(snapshot.Lines);
        Assert.Empty(snapshot.Bids);
        Assert.Empty(snapshot.BidLines);
    }

    [Fact]
    public void Persist_MarksEveryLineBidAndBidLineChanged()
    {
        var rfqId = Guid.NewGuid();
        var line = new RfqLine(rfqId, 1, "Line", 1m);
        var bid = new RfqBid(rfqId, Guid.NewGuid(), Guid.NewGuid());
        var first = new RfqBidLine(bid.Id, line.Id, isNoBid: false, 1m, 1m, 0m);
        var second = new RfqBidLine(bid.Id, line.Id, isNoBid: true, 1m, 0m, 0m);
        var lines = new Mock<IRepository<RfqLine>>();
        var bids = new Mock<IRepository<RfqBid>>();
        var bidLines = new Mock<IRepository<RfqBidLine>>();
        var snapshot = new RfqAwardSnapshot([line], [bid], new Dictionary<Guid, IReadOnlyList<RfqBidLine>> { [bid.Id] = [first, second] });

        new RfqAwardSnapshotLoader(lines.Object, bids.Object, bidLines.Object).Persist(snapshot);

        lines.Verify(r => r.Update(line), Times.Once);
        bids.Verify(r => r.Update(bid), Times.Once);
        bidLines.Verify(r => r.Update(first), Times.Once);
        bidLines.Verify(r => r.Update(second), Times.Once);
    }

    [Fact]
    public void Persist_RejectsAMissingSnapshot() =>
        Assert.Throws<ArgumentNullException>(() => Loader().Persist(null!));

    private RfqAwardSnapshotLoader Loader() => _harness.Service<RfqAwardSnapshotLoader>();
}
