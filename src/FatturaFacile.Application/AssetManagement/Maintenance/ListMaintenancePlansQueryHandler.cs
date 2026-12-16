// <copyright file="ListMaintenancePlansQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Handles <see cref="ListMaintenancePlansQuery"/>.</summary>
/// <param name="plans">The plans.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListMaintenancePlansQueryHandler(IRepository<MaintenancePlan> plans, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListMaintenancePlansQuery, GridResult<MaintenancePlanDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<MaintenancePlanDto>> Handle(ListMaintenancePlansQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<MaintenancePlanDto>> HandleCoreAsync(ListMaintenancePlansQuery request, CancellationToken cancellationToken)
    {
        var source = plans.Query();
        if (!string.IsNullOrWhiteSpace(request.AssetId))
        {
            // A value that is not an identifier matches no plan.
            var asset = Guid.TryParse(request.AssetId, out var parsed) ? parsed : Guid.Empty;
            source = source.Where(p => p.AssetId == asset);
        }

        if (QueryFlag.IsSet(request.Active))
        {
            source = source.Where(p => p.IsActive);
        }

        var result = await gridQuery.ExecuteAsync(source.OrderBy(p => p.NextDueDate).ThenBy(p => p.PlanCode), MaintenancePlanColumns.Map, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<MaintenancePlanDto>(values);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<MaintenancePlanDto>([.. page.Items.Select(mapper.Map<MaintenancePlanDto>)], page.Total, page.CurrentPage, page.PerPage));
    }
}
