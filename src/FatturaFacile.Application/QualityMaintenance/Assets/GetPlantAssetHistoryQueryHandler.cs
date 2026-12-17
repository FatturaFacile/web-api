// <copyright file="GetPlantAssetHistoryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Maintenance;
using FatturaFacile.Application.AssetManagement.Meters;
using FatturaFacile.Application.QualityMaintenance.MaintenancePlans;
using FatturaFacile.Application.QualityMaintenance.WorkOrders;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Assets;

/// <summary>Handles <see cref="GetPlantAssetHistoryQuery"/>.</summary>
/// <param name="book">The asset book.</param>
/// <param name="plans">The plans.</param>
/// <param name="orders">The work orders.</param>
/// <param name="meters">The meter readings.</param>
/// <param name="conditions">The condition readings.</param>
/// <param name="planBook">The plan book.</param>
/// <param name="orderBook">The work order book.</param>
/// <param name="readingBook">The reading book.</param>
/// <param name="executor">The query executor.</param>
/// <param name="sender">Runs the maintenance summary of the asset module.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetPlantAssetHistoryQueryHandler(PlantAssetBook book, IRepository<MaintenancePlan> plans, IRepository<MaintenanceWorkOrder> orders, IRepository<AssetMeterReading> meters, IRepository<QmcConditionReading> conditions, QmcPlanBook planBook, QmcWorkOrderBook orderBook, ConditionReadingBook readingBook, IQueryExecutor executor, ISender sender, IMapper mapper)
    : IRequestHandler<GetPlantAssetHistoryQuery, PlantAssetHistoryDto>
{
    private const int OrderLimit = 50;

    private const int ReadingLimit = 100;

    /// <inheritdoc/>
    public Task<PlantAssetHistoryDto> Handle(GetPlantAssetHistoryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PlantAssetHistoryDto> HandleCoreAsync(GetPlantAssetHistoryQuery request, CancellationToken cancellationToken)
    {
        var asset = await book.RequireAsync(request.AssetId, cancellationToken).ConfigureAwait(false);
        var id = asset.Id;
        var planRows = await plans.ListAsync(x => x.AssetId == id, cancellationToken).ConfigureAwait(false);
        var orderRows = await executor.ToListAsync(orders.Query().Where(x => x.AssetId == id).OrderByDescending(x => x.ScheduledDate).Take(OrderLimit), cancellationToken).ConfigureAwait(false);
        var meterRows = await executor.ToListAsync(meters.Query().Where(x => x.AssetId == id).OrderByDescending(x => x.ReadAt).Take(ReadingLimit), cancellationToken).ConfigureAwait(false);
        var conditionRows = await executor.ToListAsync(conditions.Query().Where(x => x.AssetId == id).OrderByDescending(x => x.ReadAt).Take(ReadingLimit), cancellationToken).ConfigureAwait(false);
        return new PlantAssetHistoryDto
        {
            Asset = await book.DescribeAsync(asset, cancellationToken).ConfigureAwait(false),
            Plans = await planBook.DescribeAsync([.. planRows.OrderBy(x => x.PlanCode, StringComparer.Ordinal)], cancellationToken).ConfigureAwait(false),
            WorkOrders = await orderBook.DescribeAsync(orderRows, full: false, cancellationToken).ConfigureAwait(false),
            MeterReadings = [.. meterRows.Select(mapper.Map<AssetMeterReadingDto>)],
            ConditionReadings = await readingBook.DescribeAsync(conditionRows, cancellationToken).ConfigureAwait(false),
            Summary = await sender.Send(new GetMaintenanceSummaryQuery(id), cancellationToken).ConfigureAwait(false),
        };
    }
}
