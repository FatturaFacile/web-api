// <copyright file="RoutingCalculationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Routings;
using FatturaFacile.Application.ProductionMasterData.Routings.Calculation;
using FatturaFacile.Domain.Manufacturing;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The lead time, cost and revision rules of routings.</summary>
public sealed class RoutingCalculationTests
{
    [Theory]
    [InlineData("A", "B")]
    [InlineData("1", "2")]
    [InlineData("R9", "R10")]
    [InlineData("1.3", "2.0")]
    [InlineData("Z", "Z1")]
    [InlineData("v-", "v-1")]
    public void RevisionLabel_Advances(string current, string next) => Assert.Equal(next, RoutingRevisionLabel.After(current));

    [Fact]
    public void Overlap_StartsTheNextStepAfterTheFirstBatch()
    {
        var center = new ManufacturingWorkCenter { ParallelCapacityUnits = 2, EfficiencyRate = 100m, DefaultMoveTimeMinutes = 5 };
        var first = new ManufacturingOperation { RunTimeMinutesPerUnit = 2m, OverlapTransferBatchQty = 25m };
        var second = new ManufacturingOperation { RunTimeMinutesPerUnit = 2m };
        var steps = new[] { new RoutingStep(first, center, 0m), new RoutingStep(second, center, 1m) };

        var overlapped = RoutingLeadTimeCalculator.Calculate(Guid.NewGuid(), steps, 100m, includeOverlap: true, start: null);
        var serial = RoutingLeadTimeCalculator.Calculate(Guid.NewGuid(), steps, 100m, includeOverlap: false, new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc));

        // Each step runs 100 min and moves 5; the second starts after a quarter of the first plus its move.
        Assert.Equal(135m, overlapped.LeadTime.TotalMinutes);
        Assert.Equal(210m, serial.LeadTime.TotalMinutes);
        Assert.True(overlapped.Steps[0].OverlapApplied);
        Assert.Null(overlapped.LeadTime.Calendar);
        Assert.Equal(serial.Steps[1].EndAt, serial.LeadTime.Calendar!.FinishAt);
        Assert.Equal(100m, serial.Cost.Material);
    }

    [Fact]
    public void Calculate_RefusesAnEmptyRouting() =>
        Assert.Throws<ArgumentException>(() => RoutingLeadTimeCalculator.Calculate(Guid.NewGuid(), [], 1m, includeOverlap: true, start: null));

    [Fact]
    public void Operation_Minutes_IgnoreSubcontractedWork()
    {
        var own = new ManufacturingOperation { SetupTimeMinutes = 10m, RunTimeMinutesPerUnit = 2m, LaborTimeMinutesPerUnit = 3m };
        var bought = new ManufacturingOperation { OperationType = ManufacturingVocabulary.ExternalSubcontracting, SetupTimeMinutes = 10m };

        Assert.Equal(30m, own.MachineMinutesFor(10m));
        Assert.Equal(40m, own.LaborMinutesFor(10m));
        Assert.Equal(0m, bought.MachineMinutesFor(10m));
        Assert.Equal(0m, bought.LaborMinutesFor(10m));
    }
}
