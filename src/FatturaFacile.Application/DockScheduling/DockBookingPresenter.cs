// <copyright file="DockBookingPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Wms.CrossDocks;
using FatturaFacile.Domain.DockScheduling;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>Turns bookings into their contract shape.</summary>
/// <param name="catalog">The catalog.</param>
public sealed class DockBookingPresenter(DockCatalog catalog)
{
    /// <summary>Maps a booking and its dock to the appointment contract.</summary>
    /// <param name="booking">The booking.</param>
    /// <param name="dock">The dock.</param>
    /// <param name="link">The link.</param>
    /// <returns>The result.</returns>
    public static DockAppointmentDto Map(DockBooking booking, DockUnit? dock, DockBookingLinkDto? link)
    {
        ArgumentNullException.ThrowIfNull(booking);
        var yard = booking.GateCheckInAt is null && booking.CalledToDockAt is null
            ? null
            : new DockYardStateDto(booking.WaitingBay, booking.CalledDockDoorId, DockTime.Utc(booking.GateCheckInAt), DockTime.Utc(booking.CalledToDockAt), DockTime.Utc(booking.OperationsStartedAt), DockTime.Utc(booking.GateExitAt));
        var stored = DockTime.Read<AdrAssessment>(booking.AdrAssessment) ?? AdrAssessment.None;
        var adr = JsonSerializer.SerializeToNode(stored, DockTime.Json)!.AsObject();
        adr["checked_at"] = DockTime.Utc(booking.AdrCheckedAt);
        return new DockAppointmentDto(
            booking.Id,
            booking.BookingReference,
            booking.DockDoorId,
            dock is null ? null : new DockRefDto(dock.Door.Id, dock.Door.Code, dock.Name),
            booking.WarehouseId,
            booking.Direction,
            booking.ScheduledStartAt is { } start ? DockTime.Day(start) : null,
            DockTime.Utc(booking.ScheduledStartAt),
            DockTime.Utc(booking.ScheduledEndAt),
            booking.DurationMinutes,
            booking.ReferenceType,
            booking.ReferenceId,
            booking.ReferenceNumber,
            booking.PalletCount,
            booking.ParcelCount,
            booking.CargoNotes,
            booking.RequiresColdChain,
            DockTime.ReadList(booking.Equipment),
            DockTime.Read<List<DockAdrItem>>(booking.AdrItems) ?? [],
            JsonSerializer.SerializeToElement(adr, DockTime.Json),
            booking.CarrierCompanyName,
            booking.TractorPlate,
            booking.TrailerPlate,
            booking.DriverName,
            booking.DriverPhone,
            booking.DriverEmail,
            booking.DriverLanguage,
            booking.Status,
            DockTime.Utc(booking.TokenExpiresAt),
            booking.QrAccessCode,
            yard,
            link);
    }

    /// <summary>Presents bookings in their contract shape.</summary>
    /// <param name="rows">The rows.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<IReadOnlyList<DockAppointmentDto>> PresentAsync(IReadOnlyList<DockBooking> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentCoreAsync(rows, cancellationToken);
    }

    /// <summary>Presents bookings in their contract shape.</summary>
    /// <param name="booking">The booking.</param>
    /// <param name="link">The link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<DockAppointmentDto> PresentAsync(DockBooking booking, DockBookingLinkDto? link, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(booking);
        return PresentCoreAsync(booking, link, cancellationToken);
    }

    private async Task<IReadOnlyList<DockAppointmentDto>> PresentCoreAsync(IReadOnlyList<DockBooking> rows, CancellationToken cancellationToken)
    {
        var docks = (await catalog.ListAsync(warehouseId: null, isActive: null, cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Door.Id);
        return [.. rows.Select(b => Map(b, b.DockDoorId is { } id ? docks.GetValueOrDefault(id) : null, link: null))];
    }

    private async Task<DockAppointmentDto> PresentCoreAsync(DockBooking booking, DockBookingLinkDto? link, CancellationToken cancellationToken)
    {
        var dock = booking.DockDoorId is { } id ? await catalog.FindAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return Map(booking, dock, link);
    }
}
