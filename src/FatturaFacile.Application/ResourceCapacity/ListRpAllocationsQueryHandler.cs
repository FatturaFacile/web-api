// <copyright file="ListRpAllocationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;
using MediatR;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Handles <see cref="ListRpAllocationsQuery"/>.</summary>
/// <param name="allocations">The allocations.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="views">The views.</param>
public sealed class ListRpAllocationsQueryHandler(
    IRepository<RpResourceAllocation> allocations,
    IGridQuery gridQuery,
    RpAllocationViews views) : IRequestHandler<ListRpAllocationsQuery, GridResult<RpAllocationDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<RpAllocationDto>> Handle(ListRpAllocationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RpAllocationDto>> HandleCoreAsync(ListRpAllocationsQuery request, CancellationToken cancellationToken)
    {
        var window = request.Window;
        var source = allocations.Query();
        if (RpWindow.Date(window.From) is { } from)
        {
            source = source.Where(a => a.EndDate >= from);
        }

        if (RpWindow.Date(window.To) is { } to)
        {
            source = source.Where(a => a.StartDate <= to);
        }

        if (window.Employees() is { } employeeIds)
        {
            source = source.Where(a => employeeIds.Contains(a.EmployeeId));
        }

        if (RpFilters.Id(window.ProjectId) is { } projectId)
        {
            source = source.Where(a => a.ProjectId == projectId);
        }

        if (!string.IsNullOrEmpty(window.BookingType))
        {
            var bookingType = window.BookingType;
            source = source.Where(a => a.BookingType == bookingType);
        }

        var result = await gridQuery
            .ExecuteAsync(source.OrderBy(a => a.StartDate).ThenBy(a => a.EmployeeId).ThenBy(a => a.Id), RpAllocationColumns.Map, request.Grid, page => page, cancellationToken)
            .ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<RpAllocationDto>(result.Values!);
        }

        var built = await views.BuildAsync([.. result.Page!.Items], cancellationToken).ConfigureAwait(false);
        var byId = built.ToDictionary(a => a.Id);
        return result.Map(a => byId[a.Id]);
    }
}
