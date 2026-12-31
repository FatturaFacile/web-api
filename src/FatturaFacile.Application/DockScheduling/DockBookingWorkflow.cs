// <copyright file="DockBookingWorkflow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DockScheduling;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>Slot assignment, the mirror on the WMS dock calendar and the carrier booking link.</summary>
/// <param name="bookings">The bookings.</param>
/// <param name="calendar">The calendar.</param>
/// <param name="profiles">The scheduling attributes of the docks.</param>
/// <param name="planner">The planner.</param>
/// <param name="settings">The settings.</param>
/// <param name="clock">The clock.</param>
public sealed class DockBookingWorkflow(
    IRepository<DockBooking> bookings,
    IRepository<DockAppointment> calendar,
    IRepository<DockSchedulingDock> profiles,
    DockSlotPlanner planner,
    DockSettingsReader settings,
    IDateTimeProvider clock)
{
    /// <summary>Reads a record, refusing with 404 when it does not exist.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The request is refused.</exception>
    public async Task<DockBooking> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await bookings.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw DockErrors.NotFound("booking_not_found", "The appointment does not exist.");

    /// <summary>Books a slot of a dock for an appointment and mirrors it on the WMS dock calendar.</summary>
    /// <param name="booking">The booking.</param>
    /// <param name="dock">The dock.</param>
    /// <param name="start">The start.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes with the operation.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The request is refused.</exception>
    public Task AssignSlotAsync(DockBooking booking, DockUnit dock, DateTime start, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(booking);
        ArgumentNullException.ThrowIfNull(dock);
        return AssignSlotCoreAsync(booking, dock, start, cancellationToken);
    }

    /// <summary>Reads the WMS dock calendar entry that mirrors an appointment, if any.</summary>
    /// <param name="booking">The booking.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<DockAppointment?> CalendarEntryAsync(DockBooking booking, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(booking);
        return CalendarEntryCoreAsync(booking, cancellationToken);
    }

    /// <summary>Issues a new carrier booking link, which replaces the previous one.</summary>
    /// <param name="booking">The booking.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<DockBookingLinkDto> IssueLinkAsync(DockBooking booking, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(booking);
        return IssueLinkCoreAsync(booking, cancellationToken);
    }

    private async Task MirrorAsync(DockBooking booking, DockUnit dock, CancellationToken cancellationToken)
    {
        var slot = new DockAppointmentSlot
        {
            CarrierName = string.IsNullOrWhiteSpace(booking.CarrierCompanyName) ? booking.BookingReference : booking.CarrierCompanyName,
            Reference = booking.BookingReference,
            Direction = booking.Direction,
            StartsAt = booking.ScheduledStartAt!.Value,
            EndsAt = booking.ScheduledEndAt!.Value,
        };
        var entry = await CalendarEntryAsync(booking, cancellationToken).ConfigureAwait(false);
        var reusable = entry is not null && string.Equals(entry.Status, WmsDockAppointmentStatuses.Scheduled, StringComparison.Ordinal);
        if (reusable && entry!.DockDoorId == dock.Door.Id)
        {
            entry.Reschedule(slot);
            return;
        }

        if (reusable)
        {
            calendar.Remove(entry!);
        }

        var made = new DockAppointment(dock.Door.Id, dock.Door.WarehouseId, slot);
        made.AssignTenant(booking.TenantId);
        made.AssignCompany(dock.Door.CompanyId);
        await calendar.AddAsync(made, cancellationToken).ConfigureAwait(false);
        booking.WmsAppointmentId = made.Id;
    }

    private async Task AssignSlotCoreAsync(DockBooking booking, DockUnit dock, DateTime start, CancellationToken cancellationToken)
    {
        if (!dock.Takes(booking.RequiresColdChain, DockTime.ReadList(booking.Equipment)))
        {
            throw DockErrors.Rule("dock_incompatible", "The dock cannot take this cargo (cold chain or equipment).", (nameof(dock), dock.Door.Code));
        }

        var duration = dock.Estimate(booking.PalletCount, booking.ParcelCount).DurationMinutes;
        var end = start.AddMinutes(duration);
        await planner.EnsureFreeAsync(dock, start, end, booking.Id, cancellationToken).ConfigureAwait(false);
        booking.DockDoorId = dock.Door.Id;
        booking.WarehouseId = dock.Door.WarehouseId;
        booking.ScheduledStartAt = start;
        booking.ScheduledEndAt = end;
        booking.DurationMinutes = duration;
        if (string.Equals(booking.Status, DockStatuses.PendingCarrier, StringComparison.Ordinal))
        {
            booking.Status = DockStatuses.Confirmed;
        }

        booking.QrAccessCode ??= DockTokens.NewGateCode(booking.BookingReference);
        await MirrorAsync(booking, dock, cancellationToken).ConfigureAwait(false);
        await SerialiseAsync(dock, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Raises the version of the dock, so two concurrent bookings of it collide and the second save is refused with 409 (Laravel locked the dock).
    /// </summary>
    /// <param name="dock">The dock being booked.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes with the operation.</returns>
    private async Task SerialiseAsync(DockUnit dock, CancellationToken cancellationToken)
    {
        if (dock.Profile is { } profile)
        {
            profiles.Update(profile);
            return;
        }

        await profiles.AddAsync(
            new DockSchedulingDock { TenantId = dock.Door.TenantId, CompanyId = dock.Door.CompanyId, DockDoorId = dock.Door.Id },
            cancellationToken).ConfigureAwait(false);
    }

    private async Task<DockAppointment?> CalendarEntryCoreAsync(DockBooking booking, CancellationToken cancellationToken) =>
        booking.WmsAppointmentId is { } id ? await calendar.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;

    private async Task<DockBookingLinkDto> IssueLinkCoreAsync(DockBooking booking, CancellationToken cancellationToken)
    {
        var token = DockTokens.NewToken();
        var hours = (await settings.GetAsync(cancellationToken).ConfigureAwait(false)).BookingLinkTtlHours;
        var expires = clock.UtcNow.AddHours(hours);
        booking.TokenHash = DockTokens.Hash(token);
        booking.TokenExpiresAt = expires;
        return new DockBookingLinkDto(token, "/public/dock-booking/" + token, expires);
    }
}
