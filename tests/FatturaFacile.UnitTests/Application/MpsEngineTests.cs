// <copyright file="MpsEngineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MasterSchedule.Engine;
using FatturaFacile.Domain.MasterSchedule;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The pure engine of the master production schedule.</summary>
public sealed class MpsEngineTests
{
    private static readonly DateOnly Monday = new(2027, 3, 1);

    [Fact]
    public void Plan_CutsDaysWeeksAndMonths()
    {
        Assert.Equal(3, MpsBucketPlanner.Plan(Monday, Monday.AddDays(2), MpsVocabulary.Daily).Count);
        var weeks = MpsBucketPlanner.Plan(Monday.AddDays(2), Monday.AddDays(9), MpsVocabulary.Weekly);
        Assert.Equal([Monday.AddDays(6), Monday.AddDays(9)], weeks.Select(w => w.End));
        var months = MpsBucketPlanner.Plan(Monday, new DateOnly(2027, 4, 15), MpsVocabulary.Monthly);
        Assert.Equal([new DateOnly(2027, 3, 31), new DateOnly(2027, 4, 15)], months.Select(m => m.End));
        Assert.Equal(MpsBucketPlanner.MaxBuckets + 1, MpsBucketPlanner.Plan(Monday, Monday.AddDays(1000), MpsVocabulary.Daily).Count);
        Assert.Equal(2, weeks[0].OverlapDays(Monday, Monday.AddDays(3)));
        Assert.Equal(0, weeks[0].OverlapDays(Monday, Monday));
        Assert.True(weeks[0].Contains(Monday.AddDays(6)));
    }

    [Theory]
    [InlineData(0, MpsVocabulary.Frozen)]
    [InlineData(2, MpsVocabulary.Slushy)]
    [InlineData(5, MpsVocabulary.Liquid)]
    public void Classify_FollowsTheFences(int offset, string zone) =>
        Assert.Equal(zone, MpsTimeFences.Classify(Monday, Monday.AddDays(offset), 2, 3));

    [Fact]
    public void WindowEnd_CoversAtLeastOneDay() => Assert.Equal(Monday, MpsTimeFences.WindowEnd(Monday, 0));

    [Fact]
    public void Net_AppliesEachRule()
    {
        decimal[] forecast = [10m, 10m, 10m];
        decimal[] firm = [0m, 25m, 4m];
        Assert.Equal([10m, 25m, 10m], MpsNetting.Net(forecast, firm, MpsVocabulary.MaxOfForecastOrActual, 1, 1).Select(n => n.Net));
        Assert.Equal([10m, 35m, 14m], MpsNetting.Net(forecast, firm, MpsVocabulary.ForecastPlusActual, 1, 1).Select(n => n.Net));
        Assert.Equal([0m, 25m, 5m], MpsNetting.Net(forecast, firm, MpsVocabulary.BackwardForward, 1, 1).Select(n => n.Net));
    }

    [Theory]
    [InlineData(MpsVocabulary.LotForLot, 0, 0, 7)]
    [InlineData(MpsVocabulary.FixedOrderQty, 5, 0, 10)]
    [InlineData(MpsVocabulary.EconomicOrderQty, 20, 0, 20)]
    [InlineData(MpsVocabulary.LotForLot, 0, 4, 8)]
    public void Size_AppliesPolicyMinimumAndMultiple(string policy, int fixedQty, int multiple, int expected) =>
        Assert.Equal(expected, MpsProjection.Size(7m, new MpsParameters(policy, 0m, 0m, fixedQty, Multiple: multiple)));

    [Fact]
    public void Size_IsZeroWithoutRequirement() => Assert.Equal(0m, MpsProjection.Size(0m, new MpsParameters(MpsVocabulary.LotForLot, 0m, 0m)));

    [Fact]
    public void Project_CoversPeriodsKeepsFrozenAndTypedReceipts()
    {
        MpsBucketInput[] buckets =
        [
            new(5m, 2m, Frozen: true, Confirmed: null, ConfirmedIsManual: false),
            new(5m, 1m, Frozen: false, Confirmed: null, ConfirmedIsManual: false),
            new(5m, 3m, Frozen: false, Confirmed: null, ConfirmedIsManual: false),
            new(5m, 0m, Frozen: false, Confirmed: 9m, ConfirmedIsManual: true),
        ];
        var rows = MpsProjection.Project(buckets, new MpsParameters(MpsVocabulary.PeriodOrderQty, 8m, 2m, CoverBuckets: 2));

        Assert.Equal(3m, rows[0].Balance);
        Assert.Null(rows[0].Confirmed);
        Assert.Equal(6m, rows[0].Atp);
        Assert.Equal(9m, rows[1].Suggested);
        Assert.Null(rows[2].Atp);
        Assert.Equal(9m, rows[3].Receipt);
        Assert.Equal(9m, rows[3].Atp);
    }

    [Fact]
    public void Calculate_LoadsCentersAndFlagsOverloads()
    {
        var center = Guid.NewGuid();
        var item = Guid.NewGuid();
        var routings = new Dictionary<Guid, IReadOnlyList<MpsRoutingLoad>> { [item] = [new(center, 1m, 0.5m)] };
        var available = new Dictionary<Guid, IReadOnlyList<decimal>> { [center] = [8m, 0m, 0m, 4m] };

        var loads = MpsRccp.Calculate([(0, item, 10m), (1, item, 2m), (3, item, 0m), (3, Guid.NewGuid(), 5m)], routings, available);

        Assert.Equal([75m, MpsRccp.MaxLoadPct, 0m, 0m], loads.Select(l => l.LoadPct));
        Assert.Equal([false, true, false, false], loads.Select(l => l.Overloaded));
    }
}
