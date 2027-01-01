// <copyright file="DockYardHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Factors;
using FatturaFacile.Domain.DockScheduling;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The live yard: board, display, calling a truck, the steps of a visit and force majeure.</summary>
/// <param name="bookings">The bookings.</param>
/// <param name="catalog">The catalog.</param>
/// <param name="ledger">The ledger.</param>
/// <param name="workflow">The workflow.</param>
/// <param name="yard">The yard.</param>
/// <param name="settings">The settings.</param>
/// <param name="dictionary">The dictionary.</param>
/// <param name="sms">The sms.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DockYardHandlers(
    IRepository<DockBooking> bookings,
    DockCatalog catalog,
    DockLedger ledger,
    DockBookingWorkflow workflow,
    DockYardOperations yard,
    DockSettingsReader settings,
    DockDictionary dictionary,
    ISmsSender sms,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetDockYardBoardQuery, DockYardBoardDto>,
    IRequestHandler<GetDockYardDisplayQuery, DockDisplayDto>,
    IRequestHandler<CallTruckToDockCommand, DockYardCardDto>,
    IRequestHandler<AdvanceDockVisitCommand, DockYardCardDto>,
    IRequestHandler<MarkDockForceMajeureCommand, DockYardCardDto>
{
    /// <inheritdoc/>
    public async Task<DockYardBoardDto> Handle(GetDockYardBoardQuery request, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var current = await settings.GetAsync(cancellationToken).ConfigureAwait(false);
        var rows = await bookings.ListAsync(b => (b.GateCheckInAt != null && b.GateExitAt == null) || b.Status == DockStatuses.Confirmed, cancellationToken).ConfigureAwait(false);
        var docks = (await catalog.ListAsync(warehouseId: null, isActive: null, cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Door.Id);
        DockYardCardDto Card(DockBooking b) =>
            DockYardOperations.Card(b, (b.CalledDockDoorId ?? b.DockDoorId) is { } id ? docks.GetValueOrDefault(id) : null, current, now);
        var ordered = rows.OrderBy(b => b.ScheduledStartAt).ToList();
        var inYard = ordered.Where(b => b.GateCheckInAt is not null).ToList();
        var queued = inYard.Where(IsWaiting).Select(Card).ToList();
        var atDock = inYard.Where(b => !IsWaiting(b)).Select(Card).ToList();
        var today = DockTime.Day(now);
        var notArrived = ordered
            .Where(b => b.GateCheckInAt is null && b.ScheduledStartAt is { } s && DockTime.Day(s) == today)
            .ToList();
        var late = notArrived.Where(b => DockTime.Utc(b.ScheduledStartAt!.Value).AddMinutes(current.LateArrivalToleranceMinutes) < now).ToList();
        var expected = notArrived.Except(late).ToList();
        var over = queued.Concat(atDock).Count(c => string.Equals(c.Severity, "critical", StringComparison.Ordinal) || c.RemainingGraceMinutes == 0);
        return new DockYardBoardDto(
            current.GracePeriodMinutes,
            new DockThresholdsDto(Math.Max(1, current.GracePeriodMinutes - 30), Math.Max(1, current.GracePeriodMinutes - 5)),
            now,
            new DockYardKpisDto(queued.Count, atDock.Count, expected.Count, late.Count, over),
            queued,
            atDock,
            [.. expected.Select(Card)],
            [.. late.Select(Card)]);
    }

    /// <inheritdoc/>
    public async Task<DockDisplayDto> Handle(GetDockYardDisplayQuery request, CancellationToken cancellationToken)
    {
        var rows = await bookings.ListAsync(
            b => b.CalledToDockAt != null && b.GateExitAt == null && (b.Status == DockStatuses.CalledToDock || b.Status == DockStatuses.LoadingUnloading),
            cancellationToken).ConfigureAwait(false);
        var docks = (await catalog.ListAsync(warehouseId: null, isActive: null, cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Door.Id);
        DockDisplayCallDto Call(DockBooking booking)
        {
            var dock = booking.CalledDockDoorId is { } id ? docks.GetValueOrDefault(id) : null;
            return new DockDisplayCallDto(booking.Id, booking.TractorPlate, booking.TrailerPlate, dock?.Door.Code, dock?.Name, DockTime.Utc(booking.CalledToDockAt), booking.Status);
        }

        return new DockDisplayDto(clock.UtcNow, [.. rows.OrderByDescending(b => b.CalledToDockAt).Take(24).Select(Call)]);
    }

    /// <inheritdoc/>
    public Task<DockYardCardDto> Handle(CallTruckToDockCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<DockYardCardDto> Handle(AdvanceDockVisitCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<DockYardCardDto> Handle(MarkDockForceMajeureCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool IsWaiting(DockBooking booking) =>
        string.Equals(booking.Status, DockStatuses.InYardQueue, StringComparison.Ordinal) || string.Equals(booking.Status, DockStatuses.CheckedIn, StringComparison.Ordinal);

    private static void Require(DockBooking booking, string status, string code, string message)
    {
        if (!string.Equals(booking.Status, status, StringComparison.Ordinal))
        {
            throw DockErrors.Conflict(code, message, (nameof(status), booking.Status));
        }
    }

    private async Task NotifyAsync(DockBooking booking, DockUnit dock, IReadOnlyList<string>? channels, CancellationToken cancellationToken)
    {
        var wanted = channels is { Count: > 0 } ? channels : ["display"];
        var message = await dictionary.TextAsync(
            booking.DriverLanguage,
            "NOTIFY.CALL_TO_DOCK",
            cancellationToken,
            ("plate", booking.TractorPlate),
            ("dock", dock.Door.Code),
            ("reference", booking.BookingReference)).ConfigureAwait(false);
        var sentAt = clock.UtcNow;
        var log = DockTime.Read<List<Dictionary<string, object?>>>(booking.NotificationLog) ?? [];
        foreach (var channel in DockStatuses.Channels.Where(c => wanted.Contains(c, StringComparer.Ordinal)))
        {
            var status = "displayed";
            if (!string.Equals(channel, "display", StringComparison.Ordinal))
            {
                status = "queued";
                if (string.IsNullOrWhiteSpace(booking.DriverPhone))
                {
                    status = "skipped";
                }
                else if (string.Equals(channel, "sms", StringComparison.Ordinal))
                {
                    await sms.SendAsync(booking.DriverPhone, message, cancellationToken).ConfigureAwait(false);
                    status = "sent";
                }
            }

            log.Add(new Dictionary<string, object?>(StringComparer.Ordinal) { ["channel"] = channel, ["status"] = status, ["message"] = message, ["dock"] = dock.Door.Code, ["sent_at"] = sentAt });
        }

        booking.NotificationLog = DockTime.Write(log);
    }

    private async Task<DockYardCardDto> HandleCoreAsync(CallTruckToDockCommand request, CancellationToken cancellationToken)
    {
        var booking = await workflow.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (booking.GateCheckInAt is null || !IsWaiting(booking))
        {
            throw DockErrors.Conflict("not_waiting_in_yard", "Only a truck waiting in the yard can be called to a dock.", ("status", booking.Status));
        }

        var dockId = request.DockId ?? booking.DockDoorId;
        var dock = dockId is { } id ? await catalog.FindAsync(id, cancellationToken).ConfigureAwait(false) : null;
        if (dock?.Door.IsActive != true)
        {
            throw DockErrors.Rule("dock_required", "Choose an active dock to call the truck to.");
        }

        // The truck being called is still waiting in the store, so it never counts as the one occupying the dock.
        var doorId = dock.Door.Id;
        if (await bookings.AnyAsync(
            b => b.CalledDockDoorId == doorId && b.GateExitAt == null && (b.Status == DockStatuses.CalledToDock || b.Status == DockStatuses.LoadingUnloading),
            cancellationToken).ConfigureAwait(false))
        {
            throw DockErrors.Conflict("dock_busy", "Another truck is already called to or working at this dock.", ("dock", dock.Door.Code));
        }

        booking.CalledDockDoorId = doorId;
        booking.CalledToDockAt = clock.UtcNow;
        booking.Status = DockStatuses.CalledToDock;
        await ledger.RecordAsync(booking, "CALLED_TO_DOCK", new Dictionary<string, string>(StringComparer.Ordinal) { ["dock"] = dock.Door.Code }, cancellationToken).ConfigureAwait(false);
        await NotifyAsync(booking, dock, request.Channels, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await yard.CardAsync(booking, cancellationToken).ConfigureAwait(false);
    }

    private async Task<DockYardCardDto> HandleCoreAsync(AdvanceDockVisitCommand request, CancellationToken cancellationToken)
    {
        var booking = await workflow.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        string milestone;
        switch (request.Step)
        {
            case DockVisitStep.Start:
                Require(booking, DockStatuses.CalledToDock, "not_called_to_dock", "The truck has to be called to a dock before the operations start.");
                booking.OperationsStartedAt = now;
                booking.Status = DockStatuses.LoadingUnloading;
                milestone = "OPERATIONS_STARTED";
                break;
            case DockVisitStep.Complete:
                Require(booking, DockStatuses.LoadingUnloading, "operations_not_started", "The loading / unloading has not started.");
                booking.OperationsCompletedAt = now;
                booking.Status = DockStatuses.Completed;
                var entry = await workflow.CalendarEntryAsync(booking, cancellationToken).ConfigureAwait(false);
                if (entry is not null && string.Equals(entry.Status, WmsDockAppointmentStatuses.CheckedIn, StringComparison.Ordinal))
                {
                    entry.Complete(now);
                }

                milestone = "OPERATIONS_COMPLETED";
                break;
            case DockVisitStep.GateExit:
                Require(booking, DockStatuses.Completed, "operations_not_completed", "The operations have to be completed before the truck leaves.");
                booking.GateExitAt ??= now;
                milestone = "EXITED_GATE";
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(request));
        }

        await ledger.RecordAsync(booking, milestone, context: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await yard.CardAsync(booking, cancellationToken).ConfigureAwait(false);
    }

    private async Task<DockYardCardDto> HandleCoreAsync(MarkDockForceMajeureCommand request, CancellationToken cancellationToken)
    {
        var booking = await workflow.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        booking.ForceMajeureReason = request.Reason;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await yard.CardAsync(booking, cancellationToken).ConfigureAwait(false);
    }
}
