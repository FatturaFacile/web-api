// <copyright file="ListPickingTasksQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>Handles <see cref="ListPickingTasksQuery"/>.</summary>
/// <param name="tasks">The tasks.</param>
/// <param name="waves">The waves.</param>
/// <param name="reader">The reader.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="currentUser">The caller.</param>
public sealed class ListPickingTasksQueryHandler(IRepository<PickingTask> tasks, IRepository<PickingWave> waves, PickingTaskReader reader, IGridQuery gridQuery, ICurrentUserService currentUser)
    : IRequestHandler<ListPickingTasksQuery, GridResult<PickingTaskDto>>
{
    /// <inheritdoc />
    public Task<GridResult<PickingTaskDto>> Handle(ListPickingTasksQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private IQueryable<PickingTask> Narrow(IQueryable<PickingTask> query, ListPickingTasksQuery request)
    {
        var floorStatuses = PickingTaskRules.FloorWaves.ToList();
        var floor = waves.Query().Where(w => floorStatuses.Contains(w.Status)).Select(w => w.Id);
        query = query.Where(t => floor.Contains(t.PickingWaveId));
        if (Guid.TryParse(request.WaveId, out var waveId))
        {
            query = query.Where(t => t.PickingWaveId == waveId);
        }

        if (Guid.TryParse(request.AssignedUserId, out var assignee))
        {
            query = query.Where(t => t.AssignedUserId == assignee);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(t => t.Status == status);
        }

        if (WmsRules.ReadBooleanFilter(request.Mine) == true && currentUser.UserId is { } me)
        {
            query = query.Where(t => t.AssignedUserId == me);
        }

        return query;
    }

    private async Task<GridResult<PickingTaskDto>> HandleCoreAsync(ListPickingTasksQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(tasks.Query(), request).OrderBy(t => t.PickingWaveId).ThenBy(t => t.HandoffSequence).ThenBy(t => t.Id);
        var result = await gridQuery.ExecuteAsync(source, PickingTaskGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<PickingTaskDto>(values);
        }

        var page = result.Page!;
        var rows = await reader.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<PickingTaskDto>(rows, page.Total, page.CurrentPage, page.PerPage));
    }
}
