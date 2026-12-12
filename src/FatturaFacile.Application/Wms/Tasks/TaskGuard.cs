// <copyright file="TaskGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Tasks;

/// <summary>
/// The business rules of a task (Laravel "TaskService::prepare"): the fields its kind needs, bins of the warehouse, an unlocked and
/// different destination, and operators who are active members of the company.
/// </summary>
/// <param name="directory">The bin directory.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="tenants">The active company.</param>
public sealed class TaskGuard(WmsBinDirectory directory, IRepository<TenantMembership> memberships, ITenantProvider tenants)
{
    /// <summary>Checks the route of a task.</summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="taskType">The kind of task.</param>
    /// <param name="stockItemId">The stock item.</param>
    /// <param name="sourceBinId">The source bin.</param>
    /// <param name="destinationBinId">The destination bin.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">A rule of the route is broken.</exception>
    public async Task EnsureRouteAsync(Guid warehouseId, string taskType, Guid? stockItemId, Guid? sourceBinId, Guid? destinationBinId, CancellationToken cancellationToken)
    {
        EnsureRequired(taskType, stockItemId, sourceBinId, destinationBinId);
        if (sourceBinId is { } source)
        {
            _ = await EnsureBinAsync(source, warehouseId, "source_bin_id", cancellationToken).ConfigureAwait(false);
        }

        if (destinationBinId is { } destination)
        {
            var bin = await EnsureBinAsync(destination, warehouseId, "destination_bin_id", cancellationToken).ConfigureAwait(false);
            if (bin.IsLocked)
            {
                throw WmsErrors.TaskBinLocked(bin.Code);
            }
        }

        if (sourceBinId is not null && sourceBinId == destinationBinId)
        {
            throw WmsErrors.TaskSameBin();
        }
    }

    /// <summary>Checks that an operator is an active member of the company.</summary>
    /// <param name="userId">The operator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The operator is not an active member.</exception>
    public async Task EnsureMemberAsync(Guid userId, CancellationToken cancellationToken)
    {
        var tenantId = tenants.TenantId;
        if (!await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == userId && m.SuspendedAt == null, cancellationToken).ConfigureAwait(false))
        {
            throw WmsErrors.TaskNotAMember();
        }
    }

    private static void EnsureRequired(string taskType, Guid? stockItemId, Guid? sourceBinId, Guid? destinationBinId)
    {
        var isPutaway = string.Equals(taskType, WmsTaskTypes.Putaway, StringComparison.Ordinal);
        var isCount = string.Equals(taskType, WmsTaskTypes.Count, StringComparison.Ordinal);
        var isPick = string.Equals(taskType, WmsTaskTypes.Pick, StringComparison.Ordinal);
        var needsSource = !isPutaway;
        var needsDestination = !isCount && !isPick;
        if (needsSource && sourceBinId is null)
        {
            throw WmsErrors.TaskFieldRequired("source_bin_id", taskType);
        }

        if (needsDestination && destinationBinId is null)
        {
            throw WmsErrors.TaskFieldRequired("destination_bin_id", taskType);
        }

        if (!isCount && stockItemId is null)
        {
            throw WmsErrors.TaskFieldRequired("stock_item_id", taskType);
        }
    }

    private async Task<WmsBinPlacement> EnsureBinAsync(Guid binId, Guid warehouseId, string field, CancellationToken cancellationToken)
    {
        var bin = await directory.FindAsync(binId, cancellationToken).ConfigureAwait(false);
        return bin is null || bin.WarehouseId != warehouseId ? throw WmsErrors.TaskBinOtherWarehouse(field) : bin;
    }
}
