// <copyright file="ListTasksQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// Handles <see cref="ListTasksQuery"/>.
/// </summary>
/// <param name="tasks">The tasks.</param>
/// <param name="reader">The task presenter.</param>
/// <param name="gridQuery">The grid executor.</param>
public sealed class ListTasksQueryHandler(IRepository<WmsTask> tasks, TaskReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListTasksQuery, GridResult<TaskDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<TaskDto>> Handle(ListTasksQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<WmsTask> Narrow(IQueryable<WmsTask> query, ListTasksQuery request)
    {
        if (Guid.TryParse(request.WarehouseId, out var warehouseId))
        {
            query = query.Where(t => t.WarehouseId == warehouseId);
        }

        if (Guid.TryParse(request.AssignedTo, out var assignee))
        {
            query = query.Where(t => t.AssignedTo == assignee);
        }

        if (Guid.TryParse(request.WaveId, out var waveId))
        {
            query = query.Where(t => t.WaveId == waveId);
        }

        if (!string.IsNullOrEmpty(request.TaskType))
        {
            var type = request.TaskType;
            query = query.Where(t => t.TaskType == type);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(t => t.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
#pragma warning disable CA1304, CA1311, CA1862, MA0011, S1449 // Translated to SQL LOWER, the case insensitive search of both engines.
            var term = request.Search.Trim().ToLower();
            query = query.Where(t => (t.Reference != null && t.Reference.ToLower().Contains(term)) || (t.Notes != null && t.Notes.ToLower().Contains(term)));
#pragma warning restore CA1304, CA1311, CA1862, MA0011, S1449
        }

        return query;
    }

    private async Task<GridResult<TaskDto>> HandleCoreAsync(ListTasksQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(tasks.Query(), request).OrderByDescending(t => t.CreatedAt).ThenByDescending(t => t.Id);
        var result = await gridQuery.ExecuteAsync(source, TaskGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<TaskDto>(values);
        }

        var page = result.Page!;
        var rows = await reader.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<TaskDto>(rows, page.Total, page.CurrentPage, page.PerPage));
    }
}
