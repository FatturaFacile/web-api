// <copyright file="WorkCenterReferences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>The records a work center refers to, and its hierarchy.</summary>
/// <param name="centers">The work centers.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="costCenters">The cost centers.</param>
/// <param name="calendars">The working calendars.</param>
public sealed class WorkCenterReferences(
    IRepository<ManufacturingWorkCenter> centers,
    IRepository<Warehouse> warehouses,
    IRepository<ControllingCostCenter> costCenters,
    IRepository<ManufacturingWorkingCalendar> calendars)
{
    private const int MaxDepth = 50;

    /// <summary>Checks the code and the referenced records.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="id">The work center being changed, or null.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckAsync(ICollection<ValidationFailure> failures, WorkCenterFields body, Guid? id, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return CheckAsyncCoreAsync(failures, body, id, cancellationToken);
    }

    /// <summary>Refuses a circular hierarchy and mutual or self alternates.</summary>
    /// <param name="center">The work center with its new values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task EnsureConsistentAsync(ManufacturingWorkCenter center, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(center);
        return EnsureConsistentAsyncCoreAsync(center, cancellationToken);
    }

    private async Task CheckAsyncCoreAsync(ICollection<ValidationFailure> failures, WorkCenterFields body, Guid? id, CancellationToken cancellationToken)
    {
        if (body.WorkCenterCode.Value is { } code && await centers.AnyAsync(c => c.WorkCenterCode == code && c.Id != id, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "work_center_code", "The work center code has already been taken.");
        }

        if (body.WarehouseId.Value is { } warehouseId && !await warehouses.AnyAsync(w => w.Id == warehouseId, cancellationToken).ConfigureAwait(false))
        {
            MasterDataRules.Invalid(failures, "warehouse_id");
        }

        if (body.CostCenterId.Value is { } costCenterId && !await costCenters.AnyAsync(c => c.Id == costCenterId, cancellationToken).ConfigureAwait(false))
        {
            MasterDataRules.Invalid(failures, "cost_center_id");
        }

        if (body.WorkingCalendarId.Value is { } calendarId && !await calendars.AnyAsync(c => c.Id == calendarId, cancellationToken).ConfigureAwait(false))
        {
            MasterDataRules.Invalid(failures, "working_calendar_id");
        }

        if (body.ParentWorkCenterId.Value is { } parentId && !await centers.AnyAsync(c => c.Id == parentId, cancellationToken).ConfigureAwait(false))
        {
            MasterDataRules.Invalid(failures, "parent_work_center_id");
        }

        var alternates = (body.AlternateWorkCenterIds.Value ?? []).Select(a => Guid.TryParse(a, out var parsed) ? parsed : Guid.Empty).Distinct().ToList();
        if (alternates.Count > 0 && await centers.CountAsync(c => alternates.Contains(c.Id), cancellationToken).ConfigureAwait(false) != alternates.Count)
        {
            MasterDataRules.Invalid(failures, "alternate_work_center_ids");
        }
    }

    private async Task EnsureConsistentAsyncCoreAsync(ManufacturingWorkCenter center, CancellationToken cancellationToken)
    {
        var cursor = center.ParentWorkCenterId;
        for (var depth = 0; cursor is { } current && depth < MaxDepth; depth++)
        {
            if (current == center.Id)
            {
                throw MasterDataErrors.WorkCenterCircular();
            }

            cursor = (await centers.GetByIdAsync(current, cancellationToken).ConfigureAwait(false))?.ParentWorkCenterId;
        }

        var ids = center.AlternateWorkCenterIds.ToList();
        if (ids.Count == 0)
        {
            return;
        }

        var alternates = await centers.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        if (ids.Contains(center.Id) || alternates.Any(a => a.AlternateWorkCenterIds.Contains(center.Id)))
        {
            throw MasterDataErrors.WorkCenterAlternate();
        }
    }
}
