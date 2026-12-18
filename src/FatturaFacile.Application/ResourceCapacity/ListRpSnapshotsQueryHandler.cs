// <copyright file="ListRpSnapshotsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;
using MediatR;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Handles <see cref="ListRpSnapshotsQuery"/>.</summary>
/// <param name="snapshots">The snapshots.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
public sealed class ListRpSnapshotsQueryHandler(
    IRepository<RpCapacitySnapshot> snapshots,
    IGridQuery gridQuery,
    IMapper mapper,
    TimeProvider clock) : IRequestHandler<ListRpSnapshotsQuery, GridResult<RpSnapshotDto>>
{
    private const int DefaultWeeks = 11;

    /// <inheritdoc/>
    public Task<GridResult<RpSnapshotDto>> Handle(ListRpSnapshotsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<RpSnapshotDto>> HandleCoreAsync(ListRpSnapshotsQuery request, CancellationToken cancellationToken)
    {
        var window = request.Window;
        var from = window.FromOr(RpLoadGrid.WeekStart(DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime)));
        var to = window.ToOr(from.AddDays(DefaultWeeks * 7));
        var firstWeek = RpLoadGrid.WeekStart(from);
        var source = snapshots.Query().Where(s => s.WeekStartDate >= firstWeek && s.WeekStartDate <= to);
        if (window.Employees() is { } employeeIds)
        {
            source = source.Where(s => employeeIds.Contains(s.EmployeeId));
        }

        var result = await gridQuery
            .ExecuteAsync(source.OrderBy(s => s.WeekStartDate).ThenBy(s => s.EmployeeId), RpSnapshotColumns.Map, request.Grid, page => page, cancellationToken)
            .ConfigureAwait(false);
        return result.IsValues ? GridResult.FromValues<RpSnapshotDto>(result.Values!) : result.Map(mapper.Map<RpSnapshotDto>);
    }
}
