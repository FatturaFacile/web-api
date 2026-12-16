// <copyright file="ControllingAllocationCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Controlling.Allocations;
using FatturaFacile.Domain.Controlling;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The overhead allocation of the controlling module.</summary>
public sealed class ControllingAllocationCalculatorTests
{
    private static readonly Guid Service = Guid.NewGuid();
    private static readonly Guid Plant = Guid.NewGuid();
    private static readonly Guid Sales = Guid.NewGuid();
    private static readonly Guid Job = Guid.NewGuid();

    [Fact]
    public void Spread_GivesTheResidualToTheLargestWeight()
    {
        Assert.Equal([33.3333m, 33.3333m, 33.3334m], AllocationSpread.Spread(100m, [1m, 1m, 1.000001m]));
        Assert.Equal([33.3334m, 33.3333m, 33.3333m], AllocationSpread.Spread(100m, [1m, 1m, 1m]));
        Assert.Equal([0m, 0m], AllocationSpread.Spread(100m, [0m, 0m]));
    }

    [Fact]
    public void Compute_RunsTheRulesInSteps_AndSkipsTheEmptyOnes()
    {
        var first = Rule(Service, "fixed_percentage", new CostAllocationRecipient("cost_center", Plant, 60m), new CostAllocationRecipient("job", Job, 40m));
        var second = Rule(Plant, "fixed_percentage", new CostAllocationRecipient("cost_center", Sales, 1m), new CostAllocationRecipient("cost_center", Service, 0m));
        var empty = Rule(Guid.NewGuid(), "headcount", new CostAllocationRecipient("cost_center", Sales, 1m));
        var weightless = Rule(Service, "square_meters", new CostAllocationRecipient("cost_center", Sales, null));

        var result = AllocationCalculator.Compute(
            [first, second, empty, weightless],
            [new AllocationPosting(Service, null, "opex", 100m, 0m), new AllocationPosting(Service, null, "revenue", 999m, 0m), new AllocationPosting(Plant, null, "direct_material", 10m, 0m)]);

        Assert.Equal([60m, 40m, 70m], result.Transfers.Select(t => t.Amount));
        Assert.Equal(170m, result.TotalAllocated);
        Assert.Equal(["empty_pool", "no_driver_weight"], result.Skipped.Select(s => s.Reason));
    }

    [Theory]
    [InlineData("direct_revenue_share", 300, 100)]
    [InlineData("direct_labor_hours", 100, 300)]
    [InlineData("direct_cogs_share", 200, 200)]
    public void Compute_MeasuresTheDriversOnTheActuals(string driver, int plant, int job)
    {
        var rule = Rule(Service, driver, new CostAllocationRecipient("cost_center", Plant, null), new CostAllocationRecipient("job", Job, null));

        var result = AllocationCalculator.Compute(
            [rule],
            [
                new AllocationPosting(Service, null, "fixed_overhead", 400m, 0m),
                new AllocationPosting(Plant, null, "revenue", 90m, 0m),
                new AllocationPosting(null, Job, "revenue", 30m, 0m),
                new AllocationPosting(Plant, null, "direct_labor", 50m, 1m),
                new AllocationPosting(null, Job, "direct_labor", 50m, 3m),
            ]);

        Assert.Equal([plant, job], result.Transfers.Select(t => t.Amount));
    }

    [Fact]
    public void Journal_BalancesTheRun_AndMirrorsIt()
    {
        var run = new CostAllocationRun { FiscalYear = 2028, FiscalMonth = 2 };
        run.EnsureIdentity();
        var transfer = new AllocationTransferDto { RuleId = Guid.NewGuid(), SourceCostCenterId = Service, RecipientType = "job", RecipientId = Job, DriverType = "headcount", Amount = 25m };

        var lines = AllocationJournal.Post(run, [transfer]).ToList();
        var mirror = AllocationJournal.Mirror(lines[1]);

        Assert.Equal(0m, lines.Sum(l => l.Amount));
        Assert.All(lines, l => Assert.Equal((new DateOnly(2028, 2, 29), "overhead_allocation", run.Id), (l.PostingDate, l.SourceType, l.AllocationRunId!.Value)));
        Assert.Equal(Service, lines[0].CostCenterId);
        Assert.Null(lines[0].JobId);
        Assert.Null(lines[1].CostCenterId);
        Assert.Equal(Job, lines[1].JobId);
        Assert.Equal((-25m, "Reversal of Overhead allocation in (headcount)"), (mirror.Amount, mirror.Description));
    }

    [Fact]
    public void Overheads_GoToTheFactsOfTheJobOrOfTheCenter()
    {
        var ofJob = new SalesMarginFact { JobId = Job, NetRevenue = 100m, SecondContributionMargin = 80m };
        var ofPlant = new SalesMarginFact { CostCenterId = Plant, SecondContributionMargin = 10m };
        var alsoPlant = new SalesMarginFact { CostCenterId = Plant, SecondContributionMargin = 10m };

        OverheadDistribution.Apply(
            [ofJob, ofPlant, alsoPlant],
            [
                new AllocationPosting(null, Job, "fixed_overhead", 30m, 0m),
                new AllocationPosting(Plant, null, "fixed_overhead", 20m, 0m),
                new AllocationPosting(Service, null, "fixed_overhead", -50m, 0m),
                new AllocationPosting(Sales, null, "fixed_overhead", 5m, 0m),
            ]);

        Assert.Equal((30m, 50m), (ofJob.AllocatedOverheadAmount, ofJob.FullIndustrialMargin));
        Assert.Equal((10m, 10m, 0m), (ofPlant.AllocatedOverheadAmount, alsoPlant.AllocatedOverheadAmount, ofPlant.FullIndustrialMargin));
    }

    private static CostAllocationRule Rule(Guid source, string driver, params CostAllocationRecipient[] recipients)
    {
        var rule = new CostAllocationRule { Name = driver, SourceCostCenterId = source, DriverType = driver, Recipients = recipients };
        rule.EnsureIdentity();
        return rule;
    }
}
