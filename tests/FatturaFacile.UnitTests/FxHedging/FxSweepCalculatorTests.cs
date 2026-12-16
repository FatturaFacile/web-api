// <copyright file="FxSweepCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Pooling;
using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.UnitTests.FxHedging;

/// <summary>The plan of the daily sweep of a cash pool under the three pooling techniques.</summary>
public sealed class FxSweepCalculatorTests
{
    private static readonly Guid First = Guid.NewGuid();
    private static readonly Guid Second = Guid.NewGuid();
    private static readonly Guid Third = Guid.NewGuid();

    [Fact]
    public void ZeroBalancing_MovesEveryAccountToZero()
    {
        var plan = FxSweepCalculator.Plan(
            FxPoolingTypes.PhysicalZeroBalancing,
            targetBalance: 999m,
            [new FxSweepInput(First, 1_000m, null, null), new FxSweepInput(Second, -400m, null, null), new FxSweepInput(Third, 0m, null, null)]);

        Assert.Equal((1_000m, 0m, FxSweepDirections.Upstream, false), (plan.Transfers[0].TransferAmount, plan.Transfers[0].BalanceAfter, plan.Transfers[0].Direction, plan.Transfers[0].IsVirtual));
        Assert.Equal((-400m, 0m, FxSweepDirections.Downstream, -400m), (plan.Transfers[1].TransferAmount, plan.Transfers[1].BalanceAfter, plan.Transfers[1].Direction, plan.Transfers[1].BalanceBefore));
        Assert.Equal((0m, FxSweepDirections.None, Third), (plan.Transfers[2].TransferAmount, plan.Transfers[2].Direction, plan.Transfers[2].ParticipantId));
        Assert.Equal((600m, 1_000m, 400m), (plan.NetToMaster, plan.UpstreamTotal, plan.DownstreamTotal));
    }

    [Fact]
    public void TargetBalancing_MovesToTheTarget_AndLeavesAnAccountInsideItsBand()
    {
        var plan = FxSweepCalculator.Plan(
            FxPoolingTypes.TargetBalancing,
            targetBalance: 500m,
            [
                new FxSweepInput(First, 800m, null, null),
                new FxSweepInput(Second, 200m, null, null),
                new FxSweepInput(Third, 700m, 100m, 900m),
                new FxSweepInput(Guid.NewGuid(), 50m, 100m, 900m),
                new FxSweepInput(Guid.NewGuid(), 950m, 100m, 900m),
                new FxSweepInput(Guid.NewGuid(), 150m, 100m, null),
                new FxSweepInput(Guid.NewGuid(), 150m, null, 900m),
            ]);

        Assert.Equal<IEnumerable<decimal>>([300m, -300m, 0m, -450m, 450m, 0m, 0m], plan.Transfers.Select(t => t.TransferAmount));
        Assert.Equal<IEnumerable<decimal>>([500m, 500m, 700m, 500m, 500m, 150m, 150m], plan.Transfers.Select(t => t.BalanceAfter));
        Assert.Equal<IEnumerable<string>>(
            [FxSweepDirections.Upstream, FxSweepDirections.Downstream, FxSweepDirections.None, FxSweepDirections.Downstream, FxSweepDirections.Upstream, FxSweepDirections.None, FxSweepDirections.None],
            plan.Transfers.Select(t => t.Direction));
        Assert.Equal((0m, 750m, 750m), (plan.NetToMaster, plan.UpstreamTotal, plan.DownstreamTotal));
    }

    [Fact]
    public void NotionalPooling_MovesNoCash_ButRecordsTheOffsetAsThePosition()
    {
        var plan = FxSweepCalculator.Plan(FxPoolingTypes.NotionalPooling, 500m, [new FxSweepInput(First, 1_000m, 1m, 2m), new FxSweepInput(Second, -250.005m, null, null), new FxSweepInput(Third, 0m, null, null)]);

        Assert.All(plan.Transfers, t => Assert.True(t.IsVirtual));
        Assert.Equal<IEnumerable<decimal>>([1_000m, -250.01m, 0m], plan.Transfers.Select(t => t.TransferAmount));
        Assert.Equal<IEnumerable<decimal>>([1_000m, -250.01m, 0m], plan.Transfers.Select(t => t.BalanceAfter));
        Assert.Equal<IEnumerable<string>>([FxSweepDirections.Virtual, FxSweepDirections.Virtual, FxSweepDirections.None], plan.Transfers.Select(t => t.Direction));
        Assert.Equal((749.99m, 1_000m, 250.01m), (plan.NetToMaster, plan.UpstreamTotal, plan.DownstreamTotal));
    }

    [Fact]
    public void Plan_IsEmpty_WithoutParticipants_AndRefusesMissingArguments()
    {
        var plan = FxSweepCalculator.Plan(FxPoolingTypes.PhysicalZeroBalancing, 0m, []);

        Assert.Empty(plan.Transfers);
        Assert.Equal((0m, 0m, 0m), (plan.NetToMaster, plan.UpstreamTotal, plan.DownstreamTotal));
        _ = Assert.Throws<ArgumentNullException>(() => FxSweepCalculator.Plan(null!, 0m, []));
        _ = Assert.Throws<ArgumentNullException>(() => FxSweepCalculator.Plan(FxPoolingTypes.TargetBalancing, 0m, null!));
    }
}
