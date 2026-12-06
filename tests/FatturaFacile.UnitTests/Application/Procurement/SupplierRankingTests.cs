// <copyright file="SupplierRankingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Srm;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierRankingTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private readonly ProcurementPeriod _period = ProcurementPeriod.Resolve(
        new ProcurementPeriodInput { From = new Optional<string?>("2026-01-01"), To = new Optional<string?>("2026-06-30") },
        ProcurementHarness.DefaultToday);

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Rank_ScoredSuppliersComeFirstThenTheUnratedByName()
    {
        var good = _harness.AddSupplier("G", "Good");
        var order = _harness.AddOrder(good.Id, "PO-1", "2026-01-01", due: "2026-02-01");
        _ = _harness.AddReceipt(good.Id, order.Id, "2026-01-20", 10m);
        var zeta = _harness.AddSupplier("Z", "Zeta");
        _ = _harness.AddOrder(zeta.Id, "PO-2", "2026-02-01");
        var beta = _harness.AddSupplier("B", "Beta");
        _ = _harness.AddOrder(beta.Id, "PO-3", "2026-03-01");

        var ratings = await Ranking().RankAsync(_period, CancellationToken.None);

        Assert.Equal(["Good", "Beta", "Zeta"], ratings.Select(r => r.SupplierName));
        Assert.Equal(("100.00", null), (ratings[0].Score, ratings[1].Score));
    }

    [Fact]
    public async Task Rank_SuppliersInvitedToAnRfqInThePeriodAreRatedToo()
    {
        var invited = _harness.AddSupplier("I", "Invited");
        var outside = _harness.AddSupplier("O", "Outside");
        _ = _harness.AddOrder(outside.Id, "PO-OLD", "2025-06-01");
        var invitation = new RfqInvitation(Guid.NewGuid(), invited.Id);
        invitation.MarkInvited(new DateTime(2026, 6, 30, 23, 0, 0, DateTimeKind.Utc));
        _harness.Repository<RfqInvitation>().Items.Add(invitation);
        var late = new RfqInvitation(Guid.NewGuid(), outside.Id);
        late.MarkInvited(new DateTime(2026, 7, 1, 0, 0, 0, DateTimeKind.Utc));
        _harness.Repository<RfqInvitation>().Items.Add(late);
        _harness.Repository<RfqInvitation>().Items.Add(new RfqInvitation(Guid.NewGuid(), outside.Id));

        var ratings = await Ranking().RankAsync(_period, CancellationToken.None);

        var rating = Assert.Single(ratings);
        Assert.Equal(("Invited", 1), (rating.SupplierName, rating.Sample.RfqInvitations));
    }

    [Fact]
    public async Task Rank_WithoutActivityIsEmpty() =>
        Assert.Empty(await Ranking().RankAsync(_period, CancellationToken.None));

    [Fact]
    public Task Rank_RejectsAMissingPeriod() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Ranking().RankAsync(null!, CancellationToken.None));

    private SupplierRanking Ranking() => _harness.Service<SupplierRanking>();
}
