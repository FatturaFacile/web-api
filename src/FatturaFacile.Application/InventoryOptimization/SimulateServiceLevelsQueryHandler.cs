// <copyright file="SimulateServiceLevelsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.InventoryOptimization;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The simulate service levels query handler.</summary>
/// <param name="latest">The latest.</param>
/// <param name="store">The store.</param>
/// <param name="currency">The currency.</param>
public sealed class SimulateServiceLevelsQueryHandler(
    LatestCalculations latest,
    OptimizationPolicyStore store,
    CurrencyReader currency) : IRequestHandler<SimulateServiceLevelsQuery, SimulationDto>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<SimulationDto> Handle(SimulateServiceLevelsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal SafetyValue(SafetyStockCalculation c, double z) =>
        Math.Round((decimal)(Math.Max(0, z) * SafetyStockFormulas.Uncertainty(c.AvgLeadTimeDays, c.DemandStdDev, c.SeasonalDailyDemand, c.LeadTimeStdDevDays)) * c.UnitCost, 4, MidpointRounding.AwayFromZero);

    private async Task<SimulationDto> HandleCoreAsync(SimulateServiceLevelsQuery request, CancellationToken cancellationToken)
    {
        var levels = request.ServiceLevels!;
        var current = OptimizationPolicyStore.Levels(await store.ForWarehouseAsync(request.WarehouseId, cancellationToken).ConfigureAwait(false));
        var rows = await latest.LoadAsync(request.WarehouseId, cancellationToken).ConfigureAwait(false);
        var quadrants = OptimizationVocabulary.Quadrants.Select(quadrant =>
        {
            var own = rows.Where(r => string.Equals(r.CombinedQuadrant, quadrant, StringComparison.Ordinal)).ToList();
            var changed = levels.TryGetValue(quadrant, out var level);
            var before = own.Sum(r => SafetyValue(r, r.ZScore));
            var after = own.Sum(r => SafetyValue(r, changed ? InverseNormal.ZScoreForServiceLevel(level) : r.ZScore));
            return new SimulationQuadrantDto(quadrant, current[quadrant], changed ? level : current[quadrant], Math.Round(before, 2, MidpointRounding.AwayFromZero), Math.Round(after, 2, MidpointRounding.AwayFromZero), Math.Round(after - before, 2, MidpointRounding.AwayFromZero));
        }).ToList();
        var delta = quadrants.Sum(q => q.Delta);
        var safety = rows.Sum(r => r.SafetyStockQty * r.UnitCost);
        var average = safety + rows.Sum(r => r.EconomicOrderQuantity / 2m * r.UnitCost);
        return new SimulationDto(
            await currency.ReadAsync(cancellationToken).ConfigureAwait(false),
            new InventoryValueDto(Math.Round(safety, 2, MidpointRounding.AwayFromZero), Math.Round(average, 2, MidpointRounding.AwayFromZero)),
            new InventoryValueDto(Math.Round(safety + delta, 2, MidpointRounding.AwayFromZero), Math.Round(average + delta, 2, MidpointRounding.AwayFromZero)),
            delta,
            quadrants);
    }
}
