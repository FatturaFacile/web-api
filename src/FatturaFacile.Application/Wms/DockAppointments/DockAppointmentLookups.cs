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
/// The check of the dock appointment form that needs the database: the dock door of the company.
/// </summary>
/// <param name="doors">The dock doors.</param>
public sealed class DockAppointmentLookups(IRepository<DockDoor> doors)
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

    private async Task CheckDoorCoreAsync(ICollection<ValidationFailure> failures, Optional<Guid?> dockDoorId, CancellationToken cancellationToken)
    {
        if (dockDoorId.Value is { } door && !await doors.AnyAsync(d => d.Id == door, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "dock_door_id", "The selected dock door id is invalid.");
        }
    }
}
