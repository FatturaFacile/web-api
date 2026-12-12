// <copyright file="DockAppointmentReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.DockAppointments;

/// <summary>
/// Presents dock appointments with the summary of their door.
/// </summary>
/// <param name="doors">The dock doors.</param>
public sealed class DockAppointmentReader(IRepository<DockDoor> doors)
{
    /// <summary>Presents the appointments.</summary>
    /// <param name="appointments">The appointments.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The appointments, in the same order.</returns>
    public Task<IReadOnlyList<DockAppointmentDto>> PresentAsync(IReadOnlyList<DockAppointment> appointments, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(appointments);
        return PresentCoreAsync(appointments, cancellationToken);
    }

    private async Task<IReadOnlyList<DockAppointmentDto>> PresentCoreAsync(IReadOnlyList<DockAppointment> appointments, CancellationToken cancellationToken)
    {
        var ids = appointments.Select(a => a.DockDoorId).Distinct().ToList();
        var rows = ids.Count == 0
            ? []
            : await doors.ListAsync(d => ids.Contains(d.Id), cancellationToken).ConfigureAwait(false);
        var byId = rows.ToDictionary(d => d.Id, d => new DockAppointmentDoorDto(d.Id, d.Code, d.Name));
        return appointments.Select(a => new DockAppointmentDto(
            a.Id,
            a.DockDoorId,
            a.WarehouseId,
            a.CarrierName,
            a.Reference,
            a.Direction,
            a.StartsAt,
            a.EndsAt,
            a.Status,
            a.CheckedInAt,
            a.CompletedAt,
            a.CrossDockOrderId,
            a.Notes,
            byId.GetValueOrDefault(a.DockDoorId),
            a.CreatedAt,
            a.UpdatedAt)).ToList();
    }
}
