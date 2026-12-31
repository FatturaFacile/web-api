// <copyright file="GelatoAutoBalanceSolverTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ArtisanalGelato.Services;
using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.ArtisanalGelato;

/// <summary>
/// Unit tests for <see cref="GelatoAutoBalanceSolver"/>.
/// </summary>
public sealed class GelatoAutoBalanceSolverTests
{
    private static readonly Guid MilkId = Guid.NewGuid();
    private static readonly Guid CreamId = Guid.NewGuid();
    private static readonly Guid SucroseId = Guid.NewGuid();
    private static readonly Guid DextroseId = Guid.NewGuid();
    private static readonly Guid SmpId = Guid.NewGuid();

    /// <summary>Finds an exact or closest feasible mix matching the requested targets.</summary>
    [Fact]
    public void Solve_DairyCreamTargets_ConvergesWithinTolerance()
    {
        var pool = new List<GelatoBalancingLine>
        {
            new(MilkId, 0m, 0.8m, 0m, 3.6m, 0m, 8.6m, 12.2m, 87.8m, 0m, 1.3m, MinGrams: 400m, MaxGrams: 700m),
            new(CreamId, 0m, 0.5m, 0m, 35m, 0m, 5.6m, 40.6m, 59.4m, 0m, 4.2m, MinGrams: 50m, MaxGrams: 300m),
            new(SmpId, 0m, 8m, 0m, 0.8m, 0m, 95m, 96m, 4m, 0m, 6.5m, MinGrams: 0m, MaxGrams: 80m),
            new(SucroseId, 0m, 100m, 100m, 0m, 0m, 0m, 100m, 0m, 0m, 1.1m, MinGrams: 50m, MaxGrams: 250m),
            new(DextroseId, 0m, 70m, 190m, 0m, 0m, 0m, 92m, 8m, 0m, 2.1m, MinGrams: 0m, MaxGrams: 80m),
        };

        var targets = new GelatoAutoBalanceTargets(
            Weight: 1000m,
            Pod: 180m,
            Pac: 260m,
            TotalFat: 8m,
            Slng: 9m,
            TotalSolids: 34.9m); // What the other targets imply with these ingredients

        var result = GelatoAutoBalanceSolver.Solve(pool, targets, GelatoRecipeCategories.DairyCream);

        Assert.Equal("auto_balance", result.Mode);
        Assert.Equal("EXACT", result.Status);
        Assert.NotNull(result.Weights);
        Assert.NotNull(result.Achieved);
        Assert.NotNull(result.Residuals);
        Assert.True(result.Residuals["weight"].Met);
        Assert.True(result.Residuals["pod"].Met);
    }

    /// <summary>Impossible targets return CLOSEST_FEASIBLE status.</summary>
    [Fact]
    public void Solve_InfeasibleTargets_ReturnsClosestFeasible()
    {
        var pool = new List<GelatoBalancingLine>
        {
            new(MilkId, 0m, 0.8m, 0m, 3.6m, 0m, 8.6m, 12.2m, 87.8m, 0m, 1.3m),
            new(SucroseId, 0m, 100m, 100m, 0m, 0m, 0m, 100m, 0m, 0m, 1.1m),
        };

        var targets = new GelatoAutoBalanceTargets(Weight: 1000m, TotalFat: 50m);
        var result = GelatoAutoBalanceSolver.Solve(pool, targets, GelatoRecipeCategories.DairyCream);

        Assert.Equal("CLOSEST_FEASIBLE", result.Status);
        Assert.False(result.Residuals!["total_fat"].Met);
    }

    /// <summary>Invalid weight or empty pool throws <see cref="BusinessRuleViolationException"/>.</summary>
    [Fact]
    public void Solve_InvalidInputs_ThrowBusinessRuleViolation()
    {
        var line = new GelatoBalancingLine(SucroseId, 0m, 100m, 100m, 0m, 0m, 0m, 100m, 0m, 0m, 1.1m);

        _ = Assert.Throws<BusinessRuleViolationException>(() =>
            GelatoAutoBalanceSolver.Solve([line], new GelatoAutoBalanceTargets(Weight: 0m), GelatoRecipeCategories.DairyCream));

        _ = Assert.Throws<BusinessRuleViolationException>(() =>
            GelatoAutoBalanceSolver.Solve([], new GelatoAutoBalanceTargets(Weight: 1000m), GelatoRecipeCategories.DairyCream));
    }
}
