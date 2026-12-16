// <copyright file="CascadeAllocatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.IndustrialCosting.Allocation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.IndustrialCosting;

namespace FatturaFacile.UnitTests.Application.IndustrialCosting;

/// <summary>The arithmetic of the secondary allocation.</summary>
public sealed class CascadeAllocatorTests
{
    private static readonly Guid Production = new(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1);
    private static readonly Guid First = new(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 2);
    private static readonly Guid Second = new(0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3);

    [Fact]
    public void StepDown_NeverGoesBackAndReportsTheUnallocatedCosts()
    {
        var weights = new Dictionary<(Guid Source, Guid Target), decimal> { [(First, Second)] = 1m, [(Second, First)] = 1m };

        var result = CascadeAllocator.StepDown(Centers(100m, 50m), weights);

        Assert.Equal(150m, result.Unallocated);
        Assert.Equal(100m, result.Net[Production] + result.Received[Second]);
        Assert.Single(result.Transfers);
    }

    [Fact]
    public void StepDown_PassesNothingFromAnEmptyCenter()
    {
        var weights = new Dictionary<(Guid Source, Guid Target), decimal> { [(First, Production)] = 1m };

        var result = CascadeAllocator.StepDown(Centers(0m, 0m), weights);

        Assert.Empty(result.Transfers);
        Assert.Equal(0m, result.Unallocated);
    }

    [Fact]
    public void Reciprocal_SolvesTheMutualServicesAndKeepsTheTotal()
    {
        var weights = new Dictionary<(Guid Source, Guid Target), decimal>
        {
            [(First, Second)] = 20m,
            [(First, Production)] = 80m,
            [(Second, First)] = 10m,
            [(Second, Production)] = 90m,
        };

        var result = CascadeAllocator.Reciprocal(Centers(100m, 50m), weights);

        Assert.Equal(150m, Math.Round(result.Net[Production], 2, MidpointRounding.AwayFromZero));
        Assert.Equal(0m, Math.Round(result.Net[First], 2, MidpointRounding.AwayFromZero));
        Assert.Equal(107.1429m, result.Gross[First]);
        Assert.Equal(4, result.Transfers.Count);
    }

    [Fact]
    public void Reciprocal_RefusesCentersThatOnlyServeEachOther()
    {
        var weights = new Dictionary<(Guid Source, Guid Target), decimal> { [(First, Second)] = 1m, [(Second, First)] = 1m };

        _ = Assert.Throws<FieldRuleViolationException>(() => CascadeAllocator.Reciprocal(Centers(1m, 1m), weights));
    }

    [Fact]
    public void Variances_AreZeroRatesWithoutHoursAndCapacity()
    {
        var variances = VarianceCalculator.Decompose(100m, 0m, 0m, 0m, 10m, 50m);

        Assert.Equal(new Variances(0m, 0m, 0m, 0m), variances);
    }

    private static List<CascadeCenter> Centers(decimal first, decimal second) =>
    [
        new(Production, CostCenterCategories.ProductionDirect, 3, 0m),
        new(First, CostCenterCategories.AuxiliaryService, 1, first),
        new(Second, CostCenterCategories.StructureOverhead, 2, second),
    ];
}
