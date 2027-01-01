// <copyright file="GetParameterQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.InventoryOptimization;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The get parameter query handler.</summary>
/// <param name="calculations">The calculations.</param>
/// <param name="indices">The indices.</param>
/// <param name="data">The data.</param>
/// <param name="names">The names.</param>
/// <param name="clock">The clock.</param>
public sealed class GetParameterQueryHandler(
    IRepository<SafetyStockCalculation> calculations,
    IRepository<SeasonalIndex> indices,
    OptimizationData data,
    WarehouseNames names,
    IDateTimeProvider clock) : IRequestHandler<GetParameterQuery, ParameterDetailDto>
{
    private const int SampleLimit = 50;

    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<ParameterDetailDto> Handle(GetParameterQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ParameterDetailDto> HandleCoreAsync(GetParameterQuery request, CancellationToken cancellationToken)
    {
        var row = await calculations.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw OptimizationErrors.NotFound("calculation_not_found");
        var seasonal = await indices.ListAsync(s => s.StockItemId == row.StockItemId && s.WarehouseId == row.WarehouseId, cancellationToken).ConfigureAwait(false);
        var items = await data.ItemsAsync(cancellationToken).ConfigureAwait(false);
        var since = DateOnly.FromDateTime(clock.UtcNow).AddMonths(-24);
        var samples = (await data.LeadTimesAsync(since, items, cancellationToken).ConfigureAwait(false))[row.StockItemId]
            .OrderByDescending(s => s.ReceivedOn)
            .Take(SampleLimit)
            .ToList();
        var warehouses = await names.LoadAsync(cancellationToken).ConfigureAwait(false);
        return new ParameterDetailDto(
            OptimizationViews.Parameter(row, warehouses),
            [.. seasonal.OrderBy(s => s.Month).Select(OptimizationViews.Seasonal)],
            new LeadTimeDto(row.AvgLeadTimeDays, row.LeadTimeStdDevDays, row.LeadTimeSampleSize, row.LeadTimeSource, samples));
    }
}
