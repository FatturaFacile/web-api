// <copyright file="IndexationMathTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.RecurringContracts;

namespace FatturaFacile.UnitTests.Application.RecurringContracts;

/// <summary>
/// The arithmetic of a price indexation: pass-through, floor, cap and truncation.
/// </summary>
public sealed class IndexationMathTests
{
    [Fact]
    public void Compute_PassesTheWholeChangeThroughByDefault()
    {
        var delta = IndexationMath.Compute(Clause(100m), 103m);

        Assert.Equal(3m, delta.RawPercent);
        Assert.Equal(3m, delta.AppliedPercent);
        Assert.Equal(100m, delta.OldBase);
        Assert.Equal(103m, delta.TargetValue);
    }

    [Fact]
    public void Compute_TruncatesTheQuotients()
    {
        var delta = IndexationMath.Compute(Clause(103.3m), 105.7m);

        Assert.Equal(2.3233m, delta.RawPercent);
    }

    [Fact]
    public void Compute_AppliesThePassThroughShare()
    {
        var clause = Clause(100m);
        clause.SetAdjustment(12, 50m, floorPercent: null, capPercent: null);

        var delta = IndexationMath.Compute(clause, 103m);

        Assert.Equal(3m, delta.RawPercent);
        Assert.Equal(1.5m, delta.AppliedPercent);
    }

    [Fact]
    public void Compute_RaisesTheChangeToTheFloor()
    {
        var clause = Clause(100m);
        clause.SetAdjustment(12, 100m, floorPercent: 0m, capPercent: null);

        var delta = IndexationMath.Compute(clause, 99m);

        Assert.Equal(-1m, delta.RawPercent);
        Assert.Equal(0m, delta.AppliedPercent);
    }

    [Fact]
    public void Compute_LowersTheChangeToTheCap()
    {
        var clause = Clause(100m);
        clause.SetAdjustment(12, 100m, floorPercent: null, capPercent: 2m);

        var delta = IndexationMath.Compute(clause, 103m);

        Assert.Equal(2m, delta.AppliedPercent);
    }

    [Fact]
    public void Compute_KeepsAChangeInsideTheFloorAndTheCap()
    {
        var clause = Clause(100m);
        clause.SetAdjustment(12, 100m, floorPercent: 0m, capPercent: 5m);

        var delta = IndexationMath.Compute(clause, 103m);

        Assert.Equal(3m, delta.AppliedPercent);
    }

    [Fact]
    public void Compute_RefusesABaseThatIsNotPositive()
    {
        var clause = Clause(0m);

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => IndexationMath.Compute(clause, 103m));
    }

    [Fact]
    public void Factor_IsOnePlusTheChange()
    {
        Assert.Equal(1.03m, IndexationMath.Factor(3m));
        Assert.Equal(1.023233m, IndexationMath.Factor(2.3233m));
        Assert.Equal(0.99m, IndexationMath.Factor(-1m));
    }

    [Fact]
    public void Reprice_TruncatesToFourDecimals()
    {
        Assert.Equal(103m, IndexationMath.Reprice(100m, 1.03m));
        Assert.Equal(0.3666m, IndexationMath.Reprice(0.3333m, 1.1m));
    }

    private static ContractIndexationClause Clause(decimal baseValue) =>
        new(Guid.NewGuid(), PriceIndexTypes.Published[0], baseValue, "2026-01", new DateOnly(2027, 1, 1));
}
