// <copyright file="OpenTasksReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// Counts the WMS tasks that are still to be done (Laravel "WmsDashboardService::openTasks" and "EnterpriseOverviewService::openTasks").
/// </summary>
/// <param name="tasks">The WMS tasks.</param>
/// <param name="executor">The query executor.</param>
public sealed class OpenTasksReader(IRepository<WmsTask> tasks, IQueryExecutor executor)
{
    /// <summary>Counts the open tasks by status and by type.</summary>
    /// <param name="warehouseId">The warehouse to keep, or null for all of them.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The counts.</returns>
    public async Task<OpenTasksDto> ReadAsync(Guid? warehouseId, CancellationToken cancellationToken)
    {
        var rows = await GroupAsync(warehouseId, cancellationToken).ConfigureAwait(false);
        var byStatus = new TaskStatusCountsDto(
            Sum(rows, r => string.Equals(r.Status, WmsTaskStatuses.Open, StringComparison.Ordinal)),
            Sum(rows, r => string.Equals(r.Status, WmsTaskStatuses.Assigned, StringComparison.Ordinal)),
            Sum(rows, r => string.Equals(r.Status, WmsTaskStatuses.InProgress, StringComparison.Ordinal)));
        return new OpenTasksDto(byStatus, CountByType(rows), Sum(rows, _ => true));
    }

    /// <summary>Counts the open tasks by type.</summary>
    /// <param name="warehouseId">The warehouse to keep, or null for all of them.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The counts.</returns>
    public async Task<TaskCountsDto> ReadByTypeAsync(Guid? warehouseId, CancellationToken cancellationToken) =>
        CountByType(await GroupAsync(warehouseId, cancellationToken).ConfigureAwait(false));

    private static int Sum(IReadOnlyList<OpenTaskGroup> rows, Func<OpenTaskGroup, bool> keep) => rows.Where(keep).Sum(r => r.Total);

    private static TaskCountsDto CountByType(IReadOnlyList<OpenTaskGroup> rows) => new(
        Putaway: Sum(rows, r => string.Equals(r.TaskType, WmsTaskTypes.Putaway, StringComparison.Ordinal)),
        Pick: Sum(rows, r => string.Equals(r.TaskType, WmsTaskTypes.Pick, StringComparison.Ordinal)),
        Replenish: Sum(rows, r => string.Equals(r.TaskType, WmsTaskTypes.Replenish, StringComparison.Ordinal)),
        Count: Sum(rows, r => string.Equals(r.TaskType, WmsTaskTypes.Count, StringComparison.Ordinal)),
        Move: Sum(rows, r => string.Equals(r.TaskType, WmsTaskTypes.Move, StringComparison.Ordinal)));

    private Task<IReadOnlyList<OpenTaskGroup>> GroupAsync(Guid? warehouseId, CancellationToken cancellationToken)
    {
        var active = WmsTaskStatuses.Active.ToArray();
        var query = tasks.Query().Where(t => active.Contains(t.Status));
        if (warehouseId is { } id)
        {
            query = query.Where(t => t.WarehouseId == id);
        }

        return executor.ToListAsync(
            query.GroupBy(t => new { t.Status, t.TaskType }).Select(g => new OpenTaskGroup(g.Key.Status, g.Key.TaskType, g.Count())),
            cancellationToken);
    }
}
