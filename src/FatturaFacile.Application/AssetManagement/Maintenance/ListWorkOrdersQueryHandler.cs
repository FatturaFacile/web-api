// <copyright file="ListWorkOrdersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Handles <see cref="ListWorkOrdersQuery"/>.</summary>
/// <param name="orders">The work orders.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListWorkOrdersQueryHandler(IRepository<MaintenanceWorkOrder> orders, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListWorkOrdersQuery, GridResult<MaintenanceWorkOrderDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<MaintenanceWorkOrderDto>> Handle(ListWorkOrdersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<MaintenanceWorkOrderDto>> HandleCoreAsync(ListWorkOrdersQuery request, CancellationToken cancellationToken)
    {
        var source = orders.Query();
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status;
            source = source.Where(o => o.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(request.AssetId))
        {
            var asset = Guid.TryParse(request.AssetId, out var parsed) ? parsed : Guid.Empty;
            source = source.Where(o => o.AssetId == asset);
        }

        if (!string.IsNullOrWhiteSpace(request.MaintenanceType))
        {
            var type = request.MaintenanceType;
            source = source.Where(o => o.MaintenanceType == type);
        }

        var result = await gridQuery.ExecuteAsync(source.OrderByDescending(o => o.ScheduledDate).ThenBy(o => o.WorkOrderNumber), WorkOrderColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<MaintenanceWorkOrderDto>(values);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<MaintenanceWorkOrderDto>([.. page.Items.Select(mapper.Map<MaintenanceWorkOrderDto>)], page.Total, page.CurrentPage, page.PerPage));
    }
}
