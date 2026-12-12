// <copyright file="DockAppointmentScheduler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.DockAppointments;

/// <summary>
/// The booking rules of a dock appointment (Laravel "DockAppointmentService::prepare"). A door takes one carrier at a time: a slot that
/// overlaps a scheduled or checked-in appointment of the same door is refused, and so is a door that is inactive or does not serve the
/// direction.
/// </summary>
/// <param name="doors">The dock doors.</param>
/// <param name="appointments">The dock appointments.</param>
public sealed class DockAppointmentScheduler(IRepository<DockDoor> doors, IRepository<DockAppointment> appointments)
{
    /// <summary>Checks that a slot can be booked on a door.</summary>
    /// <param name="doorId">The door.</param>
    /// <param name="slot">The slot.</param>
    /// <param name="ignored">The appointment being changed, which does not clash with itself.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The door, when the slot can be booked.</returns>
    public Task<DockDoor> EnsureBookableAsync(Guid doorId, DockAppointmentSlot slot, Guid? ignored, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(slot);
        return EnsureBookableCoreAsync(doorId, slot, ignored, cancellationToken);
    }

    private async Task<DockDoor> EnsureBookableCoreAsync(Guid doorId, DockAppointmentSlot slot, Guid? ignored, CancellationToken cancellationToken)
    {
        var door = await doors.GetByIdAsync(doorId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.DockDoorNotFound();
        if (!door.IsActive)
        {
            throw WmsErrors.DockDoorInactive(door.Code);
        }

        if (!string.Equals(door.Direction, slot.Direction, StringComparison.Ordinal) && !string.Equals(door.Direction, WmsDockDirections.Both, StringComparison.Ordinal))
        {
            throw WmsErrors.DockDoorDirection(door.Code, slot.Direction);
        }

        if (slot.EndsAt <= slot.StartsAt)
        {
            throw WmsErrors.DockEndsBeforeStart();
        }

        var start = slot.StartsAt;
        var end = slot.EndsAt;
        var busy = WmsDockAppointmentStatuses.Busy.ToArray();
        var live = await appointments.ListAsync(a => a.DockDoorId == doorId && busy.Contains(a.Status) && a.Id != ignored, cancellationToken).ConfigureAwait(false);
        var clash = live.Where(a => a.StartsAt < end && a.EndsAt > start).OrderBy(a => a.StartsAt).FirstOrDefault();
        return clash is null ? door : throw WmsErrors.DockConflict(door.Code, clash.StartsAt, clash.EndsAt);
    }
}
