// <copyright file="DockAppointmentLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.DockAppointments;

/// <summary>
/// The checks of the dock appointment form that need the database: the dock door and the cross-dock order of the company.
/// </summary>
/// <param name="doors">The dock doors.</param>
/// <param name="crossDocks">The cross-dock orders.</param>
public sealed class DockAppointmentLookups(IRepository<DockDoor> doors, IRepository<CrossDockOrder> crossDocks)
{
    /// <summary>Checks the door of a new appointment.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="dockDoorId">The door.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the check is done.</returns>
    public Task CheckDoorAsync(ICollection<ValidationFailure> failures, Optional<Guid?> dockDoorId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        return CheckDoorCoreAsync(failures, dockDoorId, cancellationToken);
    }

    /// <summary>Checks the cross-dock order of an appointment.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="crossDockOrderId">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the check is done.</returns>
    public async Task CheckCrossDockAsync(ICollection<ValidationFailure> failures, Optional<Guid?> crossDockOrderId, CancellationToken cancellationToken)
    {
        if (crossDockOrderId.Value is { } order && !await crossDocks.AnyAsync(o => o.Id == order, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "cross_dock_order_id", "The selected cross dock order id is invalid.");
        }
    }

    private async Task CheckDoorCoreAsync(ICollection<ValidationFailure> failures, Optional<Guid?> dockDoorId, CancellationToken cancellationToken)
    {
        if (dockDoorId.Value is { } door && !await doors.AnyAsync(d => d.Id == door, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "dock_door_id", "The selected dock door id is invalid.");
        }
    }
}
