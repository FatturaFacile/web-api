// <copyright file="DockPublicHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DockScheduling;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;
using IQrCodeEncoder = FatturaFacile.Application.Common.Interfaces.IQrCodeEncoder;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>
/// The anonymous carrier self-booking portal and gate kiosk. The credential (token, gate code, or reference with plate) selects the tenant.
/// </summary>
/// <param name="everyBooking">The every booking.</param>
/// <param name="bookings">The bookings.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="catalog">The catalog.</param>
/// <param name="planner">The planner.</param>
/// <param name="workflow">The workflow.</param>
/// <param name="yard">The yard.</param>
/// <param name="settings">The settings.</param>
/// <param name="dictionary">The dictionary.</param>
/// <param name="qr">The qr.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DockPublicHandlers(
    ICrossTenantReader<DockBooking> everyBooking,
    IRepository<DockBooking> bookings,
    IRepository<Warehouse> warehouses,
    DockCatalog catalog,
    DockSlotPlanner planner,
    DockBookingWorkflow workflow,
    DockYardOperations yard,
    DockSettingsReader settings,
    DockDictionary dictionary,
    IQrCodeEncoder qr,
    ITenantProvider tenants,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetDockDictionaryQuery, DockPublicDictionaryDto>,
    IRequestHandler<GetCarrierBookingQuery, DockPortalBookingDto>,
    IRequestHandler<ConfirmCarrierBookingCommand, DockAccessPassDto>,
    IRequestHandler<GetCarrierPassQuery, DockAccessPassDto>,
    IRequestHandler<LookupKioskBookingQuery, DockKioskAppointmentDto>,
    IRequestHandler<CheckInKioskCommand, DockKioskCheckInDto>
{
    private const int HorizonDays = 30;

    /// <inheritdoc/>
    public Task<DockPublicDictionaryDto> Handle(GetDockDictionaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<DockPortalBookingDto> Handle(GetCarrierBookingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<DockAccessPassDto> Handle(ConfirmCarrierBookingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<DockAccessPassDto> Handle(GetCarrierPassQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<DockKioskAppointmentDto> Handle(LookupKioskBookingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<DockKioskCheckInDto> Handle(CheckInKioskCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void EnsureOpen(DockBooking booking)
    {
        if (string.Equals(booking.Status, DockStatuses.Cancelled, StringComparison.Ordinal) || string.Equals(booking.Status, DockStatuses.NoShow, StringComparison.Ordinal))
        {
            throw DockErrors.Gone("booking_cancelled", "The appointment has been cancelled.");
        }

        if (!DockStatuses.Editable.Contains(booking.Status, StringComparer.Ordinal))
        {
            throw DockErrors.Conflict("appointment_locked", "The truck is already at the gate: the appointment cannot be changed.");
        }
    }

    private static DockPortalWarehouseDto Site(Warehouse? warehouse) => new(
        warehouse?.Name,
        warehouse is null ? null : string.Join(' ', new[] { warehouse.PostalCode, warehouse.City, warehouse.Country }.Where(p => !string.IsNullOrWhiteSpace(p))));

    private static string Svg(Common.Models.QrCodeMatrix matrix)
    {
        const int margin = 4;
        var size = matrix.Size + (margin * 2);
        var path = new StringBuilder();
        for (var row = 0; row < matrix.Size; row++)
        {
            for (var column = 0; column < matrix.Size; column++)
            {
                if (matrix.IsDark(row, column))
                {
                    _ = path.Append(System.Globalization.CultureInfo.InvariantCulture, $"M{column + margin} {row + margin}h1v1h-1z");
                }
            }
        }

        return string.Create(
            System.Globalization.CultureInfo.InvariantCulture,
            $"<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"280\" height=\"280\" viewBox=\"0 0 {size} {size}\"><rect width=\"{size}\" height=\"{size}\" fill=\"#fff\"/><path d=\"{path}\" fill=\"#000\"/></svg>");
    }

    private async Task<DockBooking> OpenByTokenAsync(string token, CancellationToken cancellationToken)
    {
        var hash = DockTokens.Hash(token);
        var found = (await everyBooking.ListAsync(b => b.TokenHash == hash && b.DeletedAt == null, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw DockErrors.NotFound("link_invalid", "The booking link is not valid.");
        return found.TokenExpiresAt is { } expires && DockTime.Utc(expires) < clock.UtcNow
            ? throw DockErrors.Gone("link_expired", "The booking link has expired.")
            : await InTenantAsync(found, cancellationToken).ConfigureAwait(false);
    }

    private async Task<DockBooking> OpenByGateAsync(string? qrCode, string? reference, string? plate, CancellationToken cancellationToken)
    {
        DockBooking? found = null;
        if (!string.IsNullOrWhiteSpace(qrCode))
        {
            var code = qrCode.Trim().ToUpperInvariant();
            found = (await everyBooking.ListAsync(b => b.QrAccessCode == code && b.DeletedAt == null, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        }
        else if (!string.IsNullOrWhiteSpace(reference) && !string.IsNullOrWhiteSpace(plate))
        {
            var wanted = reference.Trim().ToUpperInvariant();
            var candidate = (await everyBooking.ListAsync(b => b.BookingReference == wanted && b.DeletedAt == null, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
            var normalized = DockTokens.NormalizePlate(plate);
            if (candidate is not null
                && (string.Equals(DockTokens.NormalizePlate(candidate.TractorPlate), normalized, StringComparison.Ordinal)
                    || string.Equals(DockTokens.NormalizePlate(candidate.TrailerPlate), normalized, StringComparison.Ordinal)))
            {
                found = candidate;
            }
        }

        return found is null
            ? throw DockErrors.NotFound("booking_not_found", "No booking matches the code or the reference and plate.")
            : await InTenantAsync(found, cancellationToken).ConfigureAwait(false);
    }

    private async Task<DockBooking> InTenantAsync(DockBooking found, CancellationToken cancellationToken)
    {
        tenants.SetTenant(found.TenantId);
        return await bookings.GetByIdAsync(found.Id, cancellationToken).ConfigureAwait(false)
            ?? throw DockErrors.NotFound("booking_not_found", "No booking matches the code or the reference and plate.");
    }

    private async Task<DockAccessPassDto> PassAsync(DockBooking booking, CancellationToken cancellationToken)
    {
        if (string.Equals(booking.Status, DockStatuses.PendingCarrier, StringComparison.Ordinal) || booking.QrAccessCode is null)
        {
            throw DockErrors.Conflict("dock_booking_not_confirmed", "Confirm the slot to get the pass.");
        }

        var svg = Svg(qr.Encode(booking.QrAccessCode));
        var dock = booking.DockDoorId is { } id ? await catalog.FindAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var warehouse = await warehouses.GetByIdAsync(booking.WarehouseId, cancellationToken).ConfigureAwait(false);
        var instructions = new List<string>();
        for (var i = 1; i <= 3; i++)
        {
            instructions.Add(await dictionary.TextAsync(booking.DriverLanguage, string.Create(System.Globalization.CultureInfo.InvariantCulture, $"MSG.PASS_INSTRUCTION_{i}"), cancellationToken).ConfigureAwait(false));
        }

        return new DockAccessPassDto(
            booking.BookingReference,
            booking.QrAccessCode,
            svg,
            "data:image/svg+xml;base64," + Convert.ToBase64String(Encoding.UTF8.GetBytes(svg)),
            Site(warehouse),
            dock is null ? null : new DockPassDockDto(dock.Door.Code, dock.Name),
            DockTime.Utc(booking.ScheduledStartAt),
            DockTime.Utc(booking.ScheduledEndAt),
            booking.TractorPlate,
            booking.TrailerPlate,
            booking.DriverName,
            booking.CarrierCompanyName,
            booking.Status,
            instructions);
    }

    private async Task<List<DockPortalSlotDto>> SlotsOfAsync(DockBooking booking, DateOnly day, CancellationToken cancellationToken, Guid? dockId = null)
    {
        var equipment = DockTime.ReadList(booking.Equipment);
        var units = await catalog.ListAsync(booking.WarehouseId, isActive: true, cancellationToken).ConfigureAwait(false);
        var byStart = new SortedDictionary<DateTime, DockPortalSlotDto>();
        foreach (var unit in units.Where(u => (dockId is null || u.Door.Id == dockId) && u.Takes(booking.RequiresColdChain, equipment)))
        {
            var duration = unit.Estimate(booking.PalletCount, booking.ParcelCount).DurationMinutes;
            foreach (var slot in await planner.SlotsAsync(unit, day, duration, booking.Id, cancellationToken).ConfigureAwait(false))
            {
                _ = byStart.TryAdd(slot.Start, new DockPortalSlotDto(unit.Door.Id, unit.Door.Code, slot.Start, slot.End));
            }
        }

        return [.. byStart.Values];
    }

    private async Task<DockPublicDictionaryDto> HandleCoreAsync(GetDockDictionaryQuery request, CancellationToken cancellationToken)
    {
        var scope = string.Equals(request.Scope, "kiosk", StringComparison.Ordinal) ? "kiosk" : "portal";
        var prefix = "DOCK_SCHEDULING." + scope.ToUpperInvariant() + ".";
        var texts = await dictionary.TextsAsync(request.Locale, cancellationToken).ConfigureAwait(false);
        return new DockPublicDictionaryDto(
            DockDictionary.Language(request.Locale),
            scope,
            DockYardOperations.SafetyRulesVersion,
            texts.Where(t => t.Key.StartsWith(prefix, StringComparison.Ordinal)).ToDictionary(t => t.Key, t => t.Value, StringComparer.Ordinal));
    }

    private async Task<DockPortalBookingDto> HandleCoreAsync(GetCarrierBookingQuery request, CancellationToken cancellationToken)
    {
        var booking = await OpenByTokenAsync(request.Token, cancellationToken).ConfigureAwait(false);
        EnsureOpen(booking);
        var day = DockTime.ParseDay(request.Date);
        List<DockPortalSlotDto> slots = [];
        if (day is { } chosen)
        {
            slots = await SlotsOfAsync(booking, chosen, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            var today = DockTime.Day(clock.UtcNow);
            for (var offset = 0; offset <= HorizonDays && slots.Count == 0; offset++)
            {
                day = today.AddDays(offset);
                slots = await SlotsOfAsync(booking, day.Value, cancellationToken).ConfigureAwait(false);
            }
        }

        var warehouse = await warehouses.GetByIdAsync(booking.WarehouseId, cancellationToken).ConfigureAwait(false);
        return new DockPortalBookingDto(
            new DockPortalAppointmentDto(
                booking.BookingReference,
                booking.Status,
                booking.ReferenceType,
                booking.ReferenceNumber,
                booking.PalletCount,
                booking.ParcelCount,
                booking.RequiresColdChain,
                booking.DurationMinutes,
                booking.CarrierCompanyName,
                booking.TractorPlate,
                booking.TrailerPlate,
                booking.DriverName,
                booking.DriverPhone,
                booking.DriverEmail,
                booking.DriverLanguage,
                DockTime.Utc(booking.ScheduledStartAt),
                DockTime.Utc(booking.ScheduledEndAt),
                booking.DockDoorId),
            Site(warehouse),
            day!.Value,
            slots,
            DockTime.Utc(booking.TokenExpiresAt),
            string.Equals(booking.Status, DockStatuses.Confirmed, StringComparison.Ordinal),
            DockStatuses.Languages);
    }

    private async Task<DockAccessPassDto> HandleCoreAsync(ConfirmCarrierBookingCommand request, CancellationToken cancellationToken)
    {
        var booking = await OpenByTokenAsync(request.Token, cancellationToken).ConfigureAwait(false);
        EnsureOpen(booking);
        var input = request.Input;
        var start = DockTime.Utc(input.SlotStart!.Value);
        booking.TractorPlate = input.TractorPlate;
        booking.TrailerPlate = input.TrailerPlate ?? booking.TrailerPlate;
        booking.DriverName = input.DriverName;
        booking.DriverPhone = input.DriverPhone;
        booking.DriverEmail = input.DriverEmail ?? booking.DriverEmail;
        booking.DriverLanguage = input.DriverLanguage ?? booking.DriverLanguage;
        booking.CarrierCompanyName = input.CarrierCompanyName ?? booking.CarrierCompanyName;
        var day = DockTime.Day(start);
        var slot = (await SlotsOfAsync(booking, day, cancellationToken, input.DockId).ConfigureAwait(false)).Find(s => s.Start == start)
            ?? throw DockErrors.Conflict("slot_unavailable", "The slot is no longer available.");
        var dock = await catalog.RequireAsync(slot.DockId, cancellationToken).ConfigureAwait(false);
        await workflow.AssignSlotAsync(booking, dock, start, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await PassAsync(booking, cancellationToken).ConfigureAwait(false);
    }

    private async Task<DockAccessPassDto> HandleCoreAsync(GetCarrierPassQuery request, CancellationToken cancellationToken)
    {
        var booking = await OpenByTokenAsync(request.Token, cancellationToken).ConfigureAwait(false);
        return await PassAsync(booking, cancellationToken).ConfigureAwait(false);
    }

    private async Task<DockKioskAppointmentDto> HandleCoreAsync(LookupKioskBookingQuery request, CancellationToken cancellationToken)
    {
        var booking = await OpenByGateAsync(request.QrCode, request.Reference, request.Plate, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        var start = DockTime.Utc(booking.ScheduledStartAt);
        var tolerance = (await settings.GetAsync(cancellationToken).ConfigureAwait(false)).LateArrivalToleranceMinutes;
        var delay = start is { } s ? Math.Max(0, (int)(now - s).TotalMinutes) : 0;
        var dock = booking.DockDoorId is { } id ? await catalog.FindAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return new DockKioskAppointmentDto(
            booking.BookingReference,
            booking.TractorPlate,
            booking.TrailerPlate,
            booking.CarrierCompanyName,
            booking.DriverName,
            start,
            DockTime.Utc(booking.ScheduledEndAt),
            dock is null ? null : new DockPassDockDto(dock.Door.Code, dock.Name),
            booking.Status,
            string.Equals(booking.Status, DockStatuses.Confirmed, StringComparison.Ordinal),
            booking.GateCheckInAt is not null,
            start is { } planned && now < planned,
            delay > tolerance,
            delay,
            booking.DriverLanguage);
    }

    private async Task<DockKioskCheckInDto> HandleCoreAsync(CheckInKioskCommand request, CancellationToken cancellationToken)
    {
        var input = request.Input;
        var booking = await OpenByGateAsync(input.QrCode, input.Reference, input.Plate, cancellationToken).ConfigureAwait(false);
        await yard.CheckInAsync(booking, input, request.Ip, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var message = await dictionary.TextAsync(input.Locale ?? booking.DriverLanguage, "MSG.CHECK_IN_DONE", cancellationToken, ("bay", booking.WaitingBay)).ConfigureAwait(false);
        return new DockKioskCheckInDto(booking.BookingReference, booking.TractorPlate, booking.WaitingBay, DockTime.Utc(booking.GateCheckInAt), booking.Status, message);
    }
}
