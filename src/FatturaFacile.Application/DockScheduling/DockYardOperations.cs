// <copyright file="DockYardOperations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DockScheduling;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>Gate check-in and the yard card of a truck.</summary>
/// <param name="bookings">The bookings.</param>
/// <param name="catalog">The catalog.</param>
/// <param name="ledger">The ledger.</param>
/// <param name="workflow">The workflow.</param>
/// <param name="settings">The settings.</param>
/// <param name="clock">The clock.</param>
public sealed class DockYardOperations(
    IRepository<DockBooking> bookings,
    DockCatalog catalog,
    DockLedger ledger,
    DockBookingWorkflow workflow,
    DockSettingsReader settings,
    IDateTimeProvider clock)
{
    /// <summary>The version of the safety rules the driver has to accept.</summary>
    public const string SafetyRulesVersion = "DLGS81-SUVA-2026.1";

    private const int WaitingBays = 12;

    /// <summary>Computes the yard card of a truck from its booking, dock and settings.</summary>
    /// <param name="booking">The booking.</param>
    /// <param name="dock">The dock.</param>
    /// <param name="current">The current.</param>
    /// <param name="now">The now.</param>
    /// <returns>The result.</returns>
    public static DockYardCardDto Card(DockBooking booking, DockUnit? dock, DockSettingsDto current, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(booking);
        var metrics = DockLedger.Metrics(booking, current, now);
        var arrival = DockTime.Utc(booking.GateCheckInAt);
        var early = arrival is { } a && booking.ScheduledStartAt is { } s ? Math.Max(0, (int)(DockTime.Utc(s) - a).TotalMinutes) : 0;
        var chargeable = arrival is null ? 0 : Math.Max(0, metrics.TotalYardDwellMinutes - early);
        var severity = "ok";
        if (arrival is not null && chargeable >= Math.Max(1, current.GracePeriodMinutes - 5))
        {
            severity = "critical";
        }
        else if (arrival is not null && chargeable >= Math.Max(1, current.GracePeriodMinutes - 30))
        {
            severity = "warning";
        }

        return new DockYardCardDto(
            booking.Id,
            booking.BookingReference,
            booking.TractorPlate,
            booking.TrailerPlate,
            booking.CarrierCompanyName,
            booking.DriverName,
            booking.DriverPhone,
            booking.Status,
            booking.WaitingBay,
            dock is null ? null : new DockRefDto(dock.Door.Id, dock.Door.Code, dock.Name),
            booking.PalletCount,
            DockTime.Utc(booking.ScheduledStartAt),
            DockTime.Utc(booking.ScheduledEndAt),
            arrival,
            DockTime.Utc(booking.CalledToDockAt),
            DockTime.Utc(booking.OperationsStartedAt),
            metrics.TotalYardDwellMinutes,
            arrival is null ? metrics.GracePeriodMinutes : Math.Max(0, metrics.GracePeriodMinutes - chargeable),
            severity,
            metrics.IsCarrierOutOfWindow,
            metrics.CarrierDelayMinutes,
            metrics.LiabilityClassification);
    }

    /// <summary>Checks a truck in at the gate after the safety acceptance.</summary>
    /// <param name="booking">The booking.</param>
    /// <param name="input">The input.</param>
    /// <param name="ip">The ip.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes with the operation.</returns>
    public Task CheckInAsync(DockBooking booking, KioskCheckInInput input, string? ip, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(booking);
        ArgumentNullException.ThrowIfNull(input);
        return CheckInCoreAsync(booking, input, ip, cancellationToken);
    }

    /// <summary>Builds the yard card of a truck.</summary>
    /// <param name="booking">The booking.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<DockYardCardDto> CardAsync(DockBooking booking, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(booking);
        return CardCoreAsync(booking, cancellationToken);
    }

    private static void EnsureCheckInAllowed(string status)
    {
        if (string.Equals(status, DockStatuses.Confirmed, StringComparison.Ordinal))
        {
            return;
        }

        var code = status switch
        {
            DockStatuses.PendingCarrier => "dock_booking_not_confirmed",
            DockStatuses.Cancelled or DockStatuses.NoShow => "booking_cancelled",
            _ => "already_checked_in",
        };
        throw DockErrors.Conflict(code, "This booking cannot check in.", (nameof(status), status));
    }

    private async Task<string> NextBayAsync(Guid warehouseId, CancellationToken cancellationToken)
    {
        var taken = (await bookings.ListAsync(
            b => b.WarehouseId == warehouseId && b.WaitingBay != null && b.Status == DockStatuses.InYardQueue,
            cancellationToken).ConfigureAwait(false)).Select(b => b.WaitingBay).ToHashSet(StringComparer.Ordinal);
        var number = 1;
        while (number <= WaitingBays && taken.Contains(Bay(number)))
        {
            number++;
        }

        return Bay(number <= WaitingBays ? number : taken.Count + 1);

        static string Bay(int n) => string.Create(System.Globalization.CultureInfo.InvariantCulture, $"P{n:00}");
    }

    private async Task CheckInCoreAsync(DockBooking booking, KioskCheckInInput input, string? ip, CancellationToken cancellationToken)
    {
        EnsureCheckInAllowed(booking.Status);
        foreach (var item in new[] { "hi_vis_vest", "safety_shoes", "helmet" })
        {
            if (input.Ppe?.GetValueOrDefault(item) != true)
            {
                throw DockErrors.Rule("ppe_incomplete", "Every personal protective equipment item must be confirmed.", ("missing", item));
            }
        }

        if (string.IsNullOrWhiteSpace(input.SignatureData))
        {
            throw DockErrors.Rule("signature_required", "The signature of the safety rules is required.");
        }

        if (!string.Equals(input.SafetyRulesVersion, SafetyRulesVersion, StringComparison.Ordinal))
        {
            throw DockErrors.Rule("safety_rules_outdated", "The safety rules shown are not the current version.", ("version", SafetyRulesVersion));
        }

        var now = clock.UtcNow;
        booking.WaitingBay = await NextBayAsync(booking.WarehouseId, cancellationToken).ConfigureAwait(false);
        booking.SafetyData = DockTime.Write(new
        {
            SignatureHash = DockTokens.Hash(input.SignatureData),
            SignatureImage = input.SignatureData,
            input.KioskId,
            Ip = ip,
            RulesVersion = input.SafetyRulesVersion,
            input.Ppe,
            input.Locale,
            AcceptedAt = now,
        });
        booking.GateCheckInAt = now;
        booking.Status = DockStatuses.InYardQueue;
        var entry = await workflow.CalendarEntryAsync(booking, cancellationToken).ConfigureAwait(false);
        if (entry is not null && string.Equals(entry.Status, WmsDockAppointmentStatuses.Scheduled, StringComparison.Ordinal))
        {
            entry.CheckIn(now);
        }

        var context = new Dictionary<string, string>(StringComparer.Ordinal) { ["bay"] = booking.WaitingBay };
        if (input.KioskId is { } kiosk)
        {
            context["kiosk"] = kiosk;
        }

        await ledger.RecordAsync(booking, "ARRIVED_AT_GATE", context, cancellationToken).ConfigureAwait(false);
    }

    private async Task<DockYardCardDto> CardCoreAsync(DockBooking booking, CancellationToken cancellationToken)
    {
        var dockId = booking.CalledDockDoorId ?? booking.DockDoorId;
        var dock = dockId is { } id ? await catalog.FindAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return Card(booking, dock, await settings.GetAsync(cancellationToken).ConfigureAwait(false), clock.UtcNow);
    }
}
