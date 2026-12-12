// <copyright file="WaveTaskSelector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Waves;

/// <summary>
/// Chooses the open pick tasks a wave rule puts in a wave (Laravel "WaveService::plan"): the unassigned pick tasks of the rule's warehouse
/// that no wave holds, at or above the minimum priority, due within the horizon and whose reference starts with the prefix, the most urgent
/// first, up to the maximum of the rule.
/// </summary>
/// <param name="tasks">The WMS tasks.</param>
/// <param name="executor">The query executor.</param>
public sealed class WaveTaskSelector(IRepository<WmsTask> tasks, IQueryExecutor executor)
{
    /// <summary>Selects the tasks of a wave.</summary>
    /// <param name="rule">The wave rule.</param>
    /// <param name="now">The current UTC moment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tasks, most urgent first.</returns>
    public Task<IReadOnlyList<WmsTask>> SelectAsync(WaveRule rule, DateTime now, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rule);
        var warehouseId = rule.WarehouseId;
        var query = tasks.Query()
            .Where(t => t.WarehouseId == warehouseId && t.TaskType == WmsTaskTypes.Pick)
            .Where(t => t.Status == WmsTaskStatuses.Open && t.AssignedTo == null && t.WaveId == null);
        if (rule.MinPriority is { } minPriority)
        {
            query = query.Where(t => t.Priority >= minPriority);
        }

        if (rule.DueWithinHours is { } hours)
        {
            var horizon = now.AddHours(hours);
            query = query.Where(t => t.DueAt == null || t.DueAt <= horizon);
        }

        if (!string.IsNullOrEmpty(rule.ReferencePrefix))
        {
            var prefix = rule.ReferencePrefix;
            query = query.Where(t => t.Reference != null && t.Reference.StartsWith(prefix));
        }

        var ordered = query
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.DueAt == null ? 1 : 0)
            .ThenBy(t => t.DueAt)
            .ThenBy(t => t.CreatedAt)
            .ThenBy(t => t.Id)
            .Take(rule.MaxTasks);
        return executor.ToListAsync(ordered, cancellationToken);
    }
}
