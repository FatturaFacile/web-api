// <copyright file="DockBookingHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Iam.Factors;
using FatturaFacile.Application.Wms.CrossDocks;
using FatturaFacile.Domain.DockScheduling;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The appointments: list, show, book, change, reschedule, cancel and booking link.</summary>
/// <param name="bookings">The bookings.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="purchaseOrders">The purchase orders.</param>
/// <param name="everyBooking">The every booking.</param>
/// <param name="catalog">The catalog.</param>
/// <param name="workflow">The workflow.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="dictionary">The dictionary.</param>
/// <param name="sms">The sms.</param>
/// <param name="assessor">The assessor.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DockBookingHandlers(
    IRepository<DockBooking> bookings,
    IRepository<Warehouse> warehouses,
    IRepository<PurchaseOrder> purchaseOrders,
    ICrossTenantReader<DockBooking> everyBooking,
    DockCatalog catalog,
    DockBookingWorkflow workflow,
    DockBookingPresenter presenter,
    DockDictionary dictionary,
    ISmsSender sms,
    IAdrLoadAssessor assessor,
    ITenantProvider tenants,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ListDockBookingsQuery, GridPagedResult<DockAppointmentDto>>,
    IRequestHandler<GetDockBookingQuery, DockAppointmentDto>,
    IRequestHandler<CreateDockBookingCommand, DockAppointmentDto>,
    IRequestHandler<UpdateDockBookingCommand, DockAppointmentDto>,
    IRequestHandler<RescheduleDockBookingCommand, DockAppointmentDto>,
    IRequestHandler<CancelDockBookingCommand, DockAppointmentDto>,
    IRequestHandler<CreateDockBookingLinkCommand, DockBookingLinkDto>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<DockAppointmentDto>> Handle(ListDockBookingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<DockAppointmentDto> Handle(GetDockBookingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<DockAppointmentDto> Handle(CreateDockBookingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<DockAppointmentDto> Handle(UpdateDockBookingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<DockAppointmentDto> Handle(RescheduleDockBookingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<DockAppointmentDto> Handle(CancelDockBookingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<DockBookingLinkDto> Handle(CreateDockBookingLinkCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Within(DateTime? start, DateOnly? from, DateOnly? to)
    {
        if (start is not { } at)
        {
            return true;
        }

        var day = DockTime.Day(at);
        return (from is null || day >= from) && (to is null || day <= to);
    }

    private static bool Matches(DockBooking booking, string? term) =>
        string.IsNullOrEmpty(term) || new[] { booking.BookingReference, booking.ReferenceNumber, booking.CarrierCompanyName, booking.TractorPlate }
            .Any(t => t?.Contains(term, StringComparison.OrdinalIgnoreCase) == true);

    private static void Apply(DockBooking booking, DockBookingInput input, IReadOnlySet<string>? sent)
    {
        bool Has(string name, object? value) => sent is null ? value is not null : sent.Contains(name);
        booking.Direction = input.Direction ?? booking.Direction;
        booking.ReferenceType = input.ReferenceType ?? booking.ReferenceType;
        booking.PalletCount = input.PalletCount ?? booking.PalletCount;
        booking.ParcelCount = input.ParcelCount ?? booking.ParcelCount;
        booking.RequiresColdChain = input.RequiresColdChain ?? booking.RequiresColdChain;
        booking.DriverLanguage = input.DriverLanguage ?? booking.DriverLanguage;
        booking.ReferenceId = Has("reference_id", input.ReferenceId) ? input.ReferenceId : booking.ReferenceId;
        booking.ReferenceNumber = Has("reference_number", input.ReferenceNumber) ? input.ReferenceNumber : booking.ReferenceNumber;
        booking.CargoNotes = Has("cargo_notes", input.CargoNotes) ? input.CargoNotes : booking.CargoNotes;
        booking.Equipment = Has("special_equipment_needed", input.SpecialEquipmentNeeded) ? DockTime.Write(input.SpecialEquipmentNeeded ?? []) : booking.Equipment;
        booking.AdrItems = Has("adr_items", input.AdrItems) ? DockTime.Write(input.AdrItems ?? []) : booking.AdrItems;
        booking.CarrierCompanyName = Has("carrier_company_name", input.CarrierCompanyName) ? input.CarrierCompanyName : booking.CarrierCompanyName;
        booking.TractorPlate = Has("tractor_plate", input.TractorPlate) ? input.TractorPlate : booking.TractorPlate;
        booking.TrailerPlate = Has("trailer_plate", input.TrailerPlate) ? input.TrailerPlate : booking.TrailerPlate;
        booking.DriverName = Has("driver_name", input.DriverName) ? input.DriverName : booking.DriverName;
        booking.DriverPhone = Has("driver_phone", input.DriverPhone) ? input.DriverPhone : booking.DriverPhone;
        booking.DriverEmail = Has("driver_email", input.DriverEmail) ? input.DriverEmail : booking.DriverEmail;
    }

    private async Task SendLinkAsync(DockBooking booking, DockBookingLinkDto link, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(booking.DriverPhone))
        {
            return;
        }

        var text = await dictionary.TextAsync(booking.DriverLanguage, "NOTIFY.BOOKING_LINK", cancellationToken, ("reference", booking.BookingReference), ("link", link.Path)).ConfigureAwait(false);
        await sms.SendAsync(booking.DriverPhone, text, cancellationToken).ConfigureAwait(false);
    }

    private async Task DescribeCargoAsync(DockBooking booking, CancellationToken cancellationToken)
    {
        if (string.Equals(booking.ReferenceType, DockStatuses.PurchaseOrder, StringComparison.Ordinal) && booking.ReferenceId is { } id && string.IsNullOrWhiteSpace(booking.ReferenceNumber))
        {
            booking.ReferenceNumber = (await purchaseOrders.GetByIdAsync(id, cancellationToken).ConfigureAwait(false))?.OrderNumber;
        }

        var items = (DockTime.Read<List<DockAdrItem>>(booking.AdrItems) ?? []).ConvertAll(i => new AdrLoadItem(i.ProductId, i.Quantity));
        var assessment = items.Count == 0 ? Wms.CrossDocks.AdrAssessment.None : await assessor.AssessAsync(items, cancellationToken).ConfigureAwait(false);
        booking.AdrAssessment = DockTime.Write(assessment);
        booking.AdrCheckedAt = items.Count == 0 ? null : clock.UtcNow;
    }

    private async Task<DockBooking> EditableAsync(Guid id, CancellationToken cancellationToken)
    {
        var booking = await workflow.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        return DockStatuses.Editable.Contains(booking.Status, StringComparer.Ordinal)
            ? booking
            : throw DockErrors.Conflict("appointment_locked", "The truck is already at the gate: the appointment cannot be changed.", ("status", booking.Status));
    }

    private async Task<GridPagedResult<DockAppointmentDto>> HandleCoreAsync(ListDockBookingsQuery request, CancellationToken cancellationToken)
    {
        var status = request.Status;
        var dock = request.LoadingDockId;
        var rows = await bookings.ListAsync(
            b => (string.IsNullOrEmpty(status) || b.Status == status) && (dock == null || b.DockDoorId == dock),
            cancellationToken).ConfigureAwait(false);
        var from = DockTime.ParseDay(request.DateFrom);
        var to = DockTime.ParseDay(request.DateTo);
        var term = request.Search?.Trim();
        var kept = rows
            .Where(b => Within(b.ScheduledStartAt, from, to) && Matches(b, term))
            .OrderBy(b => b.ScheduledStartAt)
            .ThenBy(b => b.CreatedAt)
            .ToList();
        var size = Math.Clamp(request.PerPage ?? 25, 1, 200);
        var page = Math.Max(1, request.Page ?? 1);
        var items = await presenter.PresentAsync([.. kept.Skip((page - 1) * size).Take(size)], cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<DockAppointmentDto>(items, kept.Count, page, size);
    }

    private async Task<DockAppointmentDto> HandleCoreAsync(GetDockBookingQuery request, CancellationToken cancellationToken)
    {
        var booking = await workflow.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(booking, link: null, cancellationToken).ConfigureAwait(false);
    }

    private async Task<DockAppointmentDto> HandleCoreAsync(CreateDockBookingCommand request, CancellationToken cancellationToken)
    {
        var input = request.Input;
        if (request.PurchaseOrderId is { } orderId)
        {
            _ = await purchaseOrders.GetByIdAsync(orderId, cancellationToken).ConfigureAwait(false)
                ?? throw DockErrors.NotFound("purchase_order_not_found", "The purchase order does not exist.");
            input = input with { ReferenceType = DockStatuses.PurchaseOrder, ReferenceId = orderId, Direction = "inbound" };
        }

        var dock = input.LoadingDockId is { } dockId ? await catalog.RequireAsync(dockId, cancellationToken).ConfigureAwait(false) : null;
        var warehouseId = dock?.Door.WarehouseId ?? input.WarehouseId
            ?? throw DockErrors.Rule("dock_warehouse_required", "A warehouse or a dock is required.");
        var warehouse = await warehouses.GetByIdAsync(warehouseId, cancellationToken).ConfigureAwait(false)
            ?? throw DockErrors.Rule("dock_warehouse_required", "A warehouse or a dock is required.");
        var start = DockTime.Utc(input.ScheduledStartAt);
        if (start is not null && dock is null)
        {
            throw DockErrors.Rule("dock_required", "A dock is required to book a slot.");
        }

        var reference = DockTokens.NewReference();
        while ((await everyBooking.CountAsync(b => b.BookingReference == reference, cancellationToken).ConfigureAwait(false)) > 0)
        {
            reference = DockTokens.NewReference();
        }

        var booking = new DockBooking
        {
            TenantId = tenants.TenantId,
            CompanyId = warehouse.CompanyId,
            WarehouseId = warehouseId,
            DockDoorId = dock?.Door.Id,
            BookingReference = reference,
        };
        Apply(booking, input, sent: null);
        await DescribeCargoAsync(booking, cancellationToken).ConfigureAwait(false);
        booking.DurationMinutes = dock?.Estimate(booking.PalletCount, booking.ParcelCount).DurationMinutes
            ?? SlotDurationCalculator.Calculate(booking.PalletCount, booking.ParcelCount, rules: null, hourlyCapacityPallets: null).DurationMinutes;
        await bookings.AddAsync(booking, cancellationToken).ConfigureAwait(false);
        if (start is { } at)
        {
            await workflow.AssignSlotAsync(booking, dock!, at, cancellationToken).ConfigureAwait(false);
        }

        var link = await workflow.IssueLinkAsync(booking, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (input.SendLink == true)
        {
            await SendLinkAsync(booking, link, cancellationToken).ConfigureAwait(false);
        }

        return await presenter.PresentAsync(booking, link, cancellationToken).ConfigureAwait(false);
    }

    private async Task<DockAppointmentDto> HandleCoreAsync(UpdateDockBookingCommand request, CancellationToken cancellationToken)
    {
        var booking = await EditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var before = booking.DurationMinutes;
        Apply(booking, request.Input, request.Sent);
        await DescribeCargoAsync(booking, cancellationToken).ConfigureAwait(false);
        var dock = booking.DockDoorId is { } id ? await catalog.FindAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var after = dock?.Estimate(booking.PalletCount, booking.ParcelCount).DurationMinutes
            ?? SlotDurationCalculator.Calculate(booking.PalletCount, booking.ParcelCount, rules: null, hourlyCapacityPallets: null).DurationMinutes;
        booking.DurationMinutes = after;
        if (dock is not null && booking.ScheduledStartAt is { } start && after != before)
        {
            await workflow.AssignSlotAsync(booking, dock, DockTime.Utc(start), cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(booking, link: null, cancellationToken).ConfigureAwait(false);
    }

    private async Task<DockAppointmentDto> HandleCoreAsync(RescheduleDockBookingCommand request, CancellationToken cancellationToken)
    {
        var booking = await EditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var dockId = request.LoadingDockId ?? booking.DockDoorId ?? throw DockErrors.Rule("dock_required", "A dock is required to book a slot.");
        var dock = await catalog.RequireAsync(dockId, cancellationToken).ConfigureAwait(false);
        await workflow.AssignSlotAsync(booking, dock, DockTime.Utc(request.ScheduledStartAt!.Value), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(booking, link: null, cancellationToken).ConfigureAwait(false);
    }

    private async Task<DockAppointmentDto> HandleCoreAsync(CancelDockBookingCommand request, CancellationToken cancellationToken)
    {
        var booking = await workflow.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!DockStatuses.Editable.Contains(booking.Status, StringComparer.Ordinal))
        {
            throw DockErrors.Conflict("dock_cannot_cancel", "Only an appointment that has not reached the gate can be cancelled.", ("status", booking.Status));
        }

        booking.Status = DockStatuses.Cancelled;
        booking.CancellationReason = request.Reason;
        booking.TokenHash = null;
        var entry = await workflow.CalendarEntryAsync(booking, cancellationToken).ConfigureAwait(false);
        if (entry is not null && string.Equals(entry.Status, WmsDockAppointmentStatuses.Scheduled, StringComparison.Ordinal))
        {
            entry.Cancel();
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(booking, link: null, cancellationToken).ConfigureAwait(false);
    }

    private async Task<DockBookingLinkDto> HandleCoreAsync(CreateDockBookingLinkCommand request, CancellationToken cancellationToken)
    {
        var booking = await EditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var link = await workflow.IssueLinkAsync(booking, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (request.Send)
        {
            await SendLinkAsync(booking, link, cancellationToken).ConfigureAwait(false);
        }

        return link;
    }
}
