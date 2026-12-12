// <copyright file="DockDoorLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.DockDoors;

/// <summary>
/// The checks of the dock door form that need the database: the warehouse of the company and the code, unique in the warehouse.
/// </summary>
/// <param name="doors">The dock doors.</param>
/// <param name="warehouses">The warehouses.</param>
public sealed class DockDoorLookups(IRepository<DockDoor> doors, IRepository<Warehouse> warehouses)
{
    /// <summary>Checks the warehouse and the code of a new door.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="code">The code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public Task CheckCreateAsync(ICollection<ValidationFailure> failures, Optional<Guid?> warehouseId, Optional<string?> code, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        return CheckCreateCoreAsync(failures, warehouseId, code, cancellationToken);
    }

    /// <summary>Checks the code of a changed door against the other doors of its warehouse.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="doorId">The door being changed.</param>
    /// <param name="code">The code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the check is done.</returns>
    public Task CheckUpdateAsync(ICollection<ValidationFailure> failures, Guid doorId, Optional<string?> code, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        return CheckUpdateCoreAsync(failures, doorId, code, cancellationToken);
    }

    private async Task CheckCreateCoreAsync(ICollection<ValidationFailure> failures, Optional<Guid?> warehouseId, Optional<string?> code, CancellationToken cancellationToken)
    {
        if (warehouseId.Value is not { } warehouse)
        {
            return;
        }

        if (!await warehouses.AnyAsync(w => w.Id == warehouse, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "warehouse_id", "The selected warehouse id is invalid.");
            return;
        }

        await CheckCodeAsync(failures, warehouse, code, ignored: null, cancellationToken).ConfigureAwait(false);
    }

    private async Task CheckUpdateCoreAsync(ICollection<ValidationFailure> failures, Guid doorId, Optional<string?> code, CancellationToken cancellationToken)
    {
        var door = await doors.GetByIdAsync(doorId, cancellationToken).ConfigureAwait(false);
        if (door is not null)
        {
            await CheckCodeAsync(failures, door.WarehouseId, code, doorId, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task CheckCodeAsync(ICollection<ValidationFailure> failures, Guid warehouse, Optional<string?> code, Guid? ignored, CancellationToken cancellationToken)
    {
        if (code.Value is { Length: > 0 and <= DockDoor.CodeMaxLength } text
            && await doors.AnyAsync(d => d.WarehouseId == warehouse && d.Code == text && d.Id != ignored, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "code", "The code has already been taken.");
        }
    }
}
