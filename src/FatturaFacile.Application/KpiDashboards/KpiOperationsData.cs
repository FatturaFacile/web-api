// <copyright file="KpiOperationsData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Finished production orders and sales opportunities, read once per request.</summary>
/// <param name="productionOrders">The production orders.</param>
/// <param name="opportunities">The opportunity forecasts.</param>
public sealed class KpiOperationsData(
    IRepository<ManufacturingProductionOrder> productionOrders,
    IRepository<SbcOpportunityForecast> opportunities)
{
    private Task<IReadOnlyList<ManufacturingProductionOrder>>? _finished;
    private Task<IReadOnlyList<SbcOpportunityForecast>>? _opportunities;

    /// <summary>The production orders with an actual end date.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The orders.</returns>
    public Task<IReadOnlyList<ManufacturingProductionOrder>> FinishedOrdersAsync(CancellationToken cancellationToken) =>
        _finished ??= productionOrders.ListAsync(o => o.ActualEndDate != null && o.Status != ManufacturingProductionOrder.Cancelled, cancellationToken);

    /// <summary>The sales opportunities.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The opportunities.</returns>
    public Task<IReadOnlyList<SbcOpportunityForecast>> OpportunitiesAsync(CancellationToken cancellationToken) =>
        _opportunities ??= opportunities.ListAsync(predicate: null, cancellationToken);
}
