// <copyright file="DockSchedulingController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.DockScheduling;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>Dock scheduling: appointments, docks, availability, settings, yard and dwell time.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/dock-scheduling")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DockSchedulingController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "dock_scheduling";

    private const string ManageModule = "dock_scheduling_manage";

    /// <summary>Lookups.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("lookups", Name = "dock-scheduling.lookups")]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Lookups(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetDockLookupsQuery(), cancellationToken).ConfigureAwait(false)));

    /// <summary>Settings.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("settings", Name = "dock-scheduling.settings.show")]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Settings(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetDockSettingsQuery(), cancellationToken).ConfigureAwait(false)));

    /// <summary>Update settings.</summary>
    /// <param name="command">The command.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("settings", Name = "dock-scheduling.settings.update")]
    [ModuleAccess(ManageModule, ModuleAccessLevel.Write)]
    public async Task<IActionResult> UpdateSettings([FromBody] UpdateDockSettingsCommand command, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, await MessageAsync("SAVED", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Docks.</summary>
    /// <param name="warehouseId">The warehouse id.</param>
    /// <param name="isActive">The is active.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("docks", Name = "dock-scheduling.docks.index")]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Docks(
        [FromQuery(Name = "warehouse_id")] Guid? warehouseId,
        [FromQuery(Name = "is_active")] string? isActive,
        CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListLoadingDocksQuery(warehouseId, Flag(isActive)), cancellationToken).ConfigureAwait(false)));

    /// <summary>Dock.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("docks/{id:guid}", Name = "dock-scheduling.docks.show")]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Dock(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetLoadingDockQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Create dock.</summary>
    /// <param name="input">The input.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("docks", Name = "dock-scheduling.docks.store")]
    [ModuleAccess(ManageModule, ModuleAccessLevel.Write)]
    public async Task<IActionResult> CreateDock([FromBody] LoadingDockInput input, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new SaveLoadingDockCommand(Id: null, input), cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(data, await MessageAsync("SAVED", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Update dock.</summary>
    /// <param name="id">The id.</param>
    /// <param name="input">The input.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("docks/{id:guid}", Name = "dock-scheduling.docks.update")]
    [ModuleAccess(ManageModule, ModuleAccessLevel.Write)]
    public async Task<IActionResult> UpdateDock(Guid id, [FromBody] LoadingDockInput input, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new SaveLoadingDockCommand(id, input), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, await MessageAsync("SAVED", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Delete dock.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpDelete("docks/{id:guid}", Name = "dock-scheduling.docks.destroy")]
    [ModuleAccess(ManageModule, ModuleAccessLevel.Write)]
    public async Task<IActionResult> DeleteDock(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteLoadingDockCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, await MessageAsync("DELETED", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Slot estimate.</summary>
    /// <param name="loadingDockId">The loading dock id.</param>
    /// <param name="palletCount">The pallet count.</param>
    /// <param name="parcelCount">The parcel count.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("slot-estimate", Name = "dock-scheduling.slot-estimate")]
    [ModuleAccess(Module)]
    public async Task<IActionResult> SlotEstimate(
        [FromQuery(Name = "loading_dock_id")] Guid? loadingDockId,
        [FromQuery(Name = "pallet_count")] int? palletCount,
        [FromQuery(Name = "parcel_count")] int? parcelCount,
        CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new EstimateDockSlotQuery(loadingDockId, palletCount, parcelCount), cancellationToken).ConfigureAwait(false)));

    /// <summary>Availability.</summary>
    /// <param name="date">The date.</param>
    /// <param name="loadingDockId">The loading dock id.</param>
    /// <param name="warehouseId">The warehouse id.</param>
    /// <param name="palletCount">The pallet count.</param>
    /// <param name="parcelCount">The parcel count.</param>
    /// <param name="requiresColdChain">The requires cold chain.</param>
    /// <param name="excludeAppointmentId">The exclude appointment id.</param>
    /// <param name="bracketEquipment">The equipment sent as "equipment[]".</param>
    /// <param name="equipment">The equipment sent as "equipment".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("availability", Name = "dock-scheduling.availability")]
    [ModuleAccess(Module)]
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The query string filters.")]
    public async Task<IActionResult> Availability(
        [FromQuery] string? date,
        [FromQuery(Name = "loading_dock_id")] Guid? loadingDockId,
        [FromQuery(Name = "warehouse_id")] Guid? warehouseId,
        [FromQuery(Name = "pallet_count")] int? palletCount,
        [FromQuery(Name = "parcel_count")] int? parcelCount,
        [FromQuery(Name = "requires_cold_chain")] string? requiresColdChain,
        [FromQuery(Name = "exclude_appointment_id")] Guid? excludeAppointmentId,
        [FromQuery(Name = "equipment[]")] string[]? bracketEquipment,
        [FromQuery(Name = "equipment")] string[]? equipment,
        CancellationToken cancellationToken)
    {
        string[] wanted = [.. (bracketEquipment ?? []).Concat(equipment ?? []).Where(e => !string.IsNullOrEmpty(e))];
        var query = new GetDockAvailabilityQuery(date, loadingDockId, warehouseId, palletCount, parcelCount, Flag(requiresColdChain) == true, wanted, excludeAppointmentId);
        return Ok(ApiResponse.Success(await mediator.Send(query, cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Appointments.</summary>
    /// <param name="dateFrom">The date from.</param>
    /// <param name="dateTo">The date to.</param>
    /// <param name="status">The status.</param>
    /// <param name="loadingDockId">The loading dock id.</param>
    /// <param name="search">The search.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The per page.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("appointments", Name = "dock-scheduling.appointments.index")]
    [ModuleAccess(Module)]
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The query string filters.")]
    public async Task<IActionResult> Appointments(
        [FromQuery(Name = "date_from")] string? dateFrom,
        [FromQuery(Name = "date_to")] string? dateTo,
        [FromQuery] string? status,
        [FromQuery(Name = "loading_dock_id")] Guid? loadingDockId,
        [FromQuery] string? search,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListDockBookingsQuery(dateFrom, dateTo, status, loadingDockId, search, page, perPage), cancellationToken).ConfigureAwait(false)));

    /// <summary>Appointment.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("appointments/{id:guid}", Name = "dock-scheduling.appointments.show")]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Appointment(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetDockBookingQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Create appointment.</summary>
    /// <param name="input">The input.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("appointments", Name = "dock-scheduling.appointments.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public Task<IActionResult> CreateAppointment([FromBody] DockBookingInput input, CancellationToken cancellationToken) =>
        BookAsync(purchaseOrderId: null, input, cancellationToken);

    /// <summary>Create for purchase order.</summary>
    /// <param name="id">The id.</param>
    /// <param name="input">The input.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("purchase-orders/{id:guid}/appointment", Name = "dock-scheduling.purchase-orders.appointment")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public Task<IActionResult> CreateForPurchaseOrder(Guid id, [FromBody] DockBookingInput input, CancellationToken cancellationToken) =>
        BookAsync(id, input, cancellationToken);

    /// <summary>Update appointment.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("appointments/{id:guid}", Name = "dock-scheduling.appointments.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> UpdateAppointment(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var (input, sent) = Read(body);
        var data = await mediator.Send(new UpdateDockBookingCommand(id, input, sent), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, await MessageAsync("SAVED", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Reschedule.</summary>
    /// <param name="id">The id.</param>
    /// <param name="command">The command.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("appointments/{id:guid}/reschedule", Name = "dock-scheduling.appointments.reschedule")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public Task<IActionResult> Reschedule(Guid id, [FromBody] RescheduleDockBookingCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return RescheduleAsync(command with { Id = id }, cancellationToken);
    }

    /// <summary>Cancel.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("appointments/{id:guid}/cancel", Name = "dock-scheduling.appointments.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> Cancel(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, CancellationToken cancellationToken)
    {
        var reason = Text(body, "reason");
        var data = await mediator.Send(new CancelDockBookingCommand(id, reason), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, await MessageAsync("CANCELLED", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Booking link.</summary>
    /// <param name="id">The id.</param>
    /// <param name="send">The send flag of the query string.</param>
    /// <param name="body">The optional body with the send flag.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("appointments/{id:guid}/booking-link", Name = "dock-scheduling.appointments.booking-link")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> BookingLink(Guid id, [FromQuery] string? send, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, CancellationToken cancellationToken)
    {
        var wanted = Flag(send) == true || (body is { ValueKind: JsonValueKind.Object } root && root.TryGetProperty("send", out var flag) && flag.ValueKind == JsonValueKind.True);
        var data = await mediator.Send(new CreateDockBookingLinkCommand(id, wanted), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, await MessageAsync("LINK_CREATED", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Yard board.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("yard/board", Name = "dock-scheduling.yard.board")]
    [ModuleAccess(Module)]
    public async Task<IActionResult> YardBoard(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetDockYardBoardQuery(), cancellationToken).ConfigureAwait(false)));

    /// <summary>Yard display.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("yard-display", Name = "dock-scheduling.yard.display")]
    [ModuleAccess(Module)]
    public async Task<IActionResult> YardDisplay(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetDockYardDisplayQuery(), cancellationToken).ConfigureAwait(false)));

    /// <summary>Call to dock.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("yard/{id:guid}/call-to-dock", Name = "dock-scheduling.yard.call-to-dock")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> CallToDock(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, CancellationToken cancellationToken)
    {
        Guid? dockId = Guid.TryParse(Text(body, "dock_id"), out var parsed) ? parsed : null;
        List<string>? channels = null;
        if (body is { ValueKind: JsonValueKind.Object } root && root.TryGetProperty("channels", out var list) && list.ValueKind == JsonValueKind.Array)
        {
            channels = [];
            using var items = list.EnumerateArray();
            foreach (var channel in items)
            {
                channels.Add(channel.ToString());
            }
        }

        var data = await mediator.Send(new CallTruckToDockCommand(id, dockId, channels), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, await MessageAsync("CALLED", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Start.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("yard/{id:guid}/start-operations", Name = "dock-scheduling.yard.start-operations")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public Task<IActionResult> Start(Guid id, CancellationToken cancellationToken) => AdvanceAsync(id, DockVisitStep.Start, "OPERATIONS_STARTED", cancellationToken);

    /// <summary>Complete.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("yard/{id:guid}/complete-operations", Name = "dock-scheduling.yard.complete-operations")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public Task<IActionResult> Complete(Guid id, CancellationToken cancellationToken) => AdvanceAsync(id, DockVisitStep.Complete, "OPERATIONS_COMPLETED", cancellationToken);

    /// <summary>Gate exit.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("yard/{id:guid}/gate-exit", Name = "dock-scheduling.yard.gate-exit")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public Task<IActionResult> GateExit(Guid id, CancellationToken cancellationToken) => AdvanceAsync(id, DockVisitStep.GateExit, "GATE_EXIT", cancellationToken);

    /// <summary>Force majeure.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("yard/{id:guid}/force-majeure", Name = "dock-scheduling.yard.force-majeure")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> ForceMajeure(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new MarkDockForceMajeureCommand(id, Text(body, "reason")), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, await MessageAsync("SAVED", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Dwell records.</summary>
    /// <param name="dateFrom">The date from.</param>
    /// <param name="dateTo">The date to.</param>
    /// <param name="carrier">The carrier.</param>
    /// <param name="liability">The liability.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The per page.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("dwell-records", Name = "dock-scheduling.dwell.index")]
    [ModuleAccess(Module)]
    public async Task<IActionResult> DwellRecords(
        [FromQuery(Name = "date_from")] string? dateFrom,
        [FromQuery(Name = "date_to")] string? dateTo,
        [FromQuery] string? carrier,
        [FromQuery] string? liability,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListDwellRecordsQuery(dateFrom, dateTo, carrier, liability, page, perPage), cancellationToken).ConfigureAwait(false)));

    /// <summary>Dwell kpis.</summary>
    /// <param name="dateFrom">The date from.</param>
    /// <param name="dateTo">The date to.</param>
    /// <param name="carrier">The carrier.</param>
    /// <param name="liability">The liability.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("dwell-records/kpis", Name = "dock-scheduling.dwell.kpis")]
    [ModuleAccess(Module)]
    public async Task<IActionResult> DwellKpis(
        [FromQuery(Name = "date_from")] string? dateFrom,
        [FromQuery(Name = "date_to")] string? dateTo,
        [FromQuery] string? carrier,
        [FromQuery] string? liability,
        CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetDwellKpisQuery(dateFrom, dateTo, carrier, liability), cancellationToken).ConfigureAwait(false)));

    /// <summary>Certificate.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("dwell-records/{id:guid}/certificate", Name = "dock-scheduling.dwell.certificate")]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Certificate(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetDwellCertificateQuery(id), cancellationToken).ConfigureAwait(false)));

    private static bool? Flag(string? value) =>
        string.IsNullOrEmpty(value) ? null : string.Equals(value, "1", StringComparison.Ordinal) || string.Equals(value, "true", StringComparison.OrdinalIgnoreCase);

    private static string? Text(JsonElement? body, string name) =>
        body is { ValueKind: JsonValueKind.Object } root && root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private static (DockBookingInput Input, IReadOnlySet<string> Sent) Read(JsonElement body)
    {
        if (body.ValueKind == JsonValueKind.Object)
        {
            try
            {
                var sent = new HashSet<string>(StringComparer.Ordinal);
                using var properties = body.EnumerateObject();
                foreach (var property in properties)
                {
                    _ = sent.Add(property.Name);
                }

                return (body.Deserialize<DockBookingInput>(DockTime.Json)!, sent);
            }
            catch (JsonException)
            {
                // Reported below as a validation failure.
            }
        }

        throw new FieldRuleViolationException("appointment_payload_invalid", "appointment", "The appointment data is not valid.");
    }

    private Task<string> MessageAsync(string key, CancellationToken cancellationToken) =>
        messages.TranslateAsync("DOCK_SCHEDULING.MSG." + key, "Operation successful", cancellationToken);

    private async Task<IActionResult> BookAsync(Guid? purchaseOrderId, DockBookingInput input, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new CreateDockBookingCommand(purchaseOrderId, input), cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(data, await MessageAsync("SAVED", cancellationToken).ConfigureAwait(false)));
    }

    private async Task<IActionResult> RescheduleAsync(RescheduleDockBookingCommand command, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, await MessageAsync("RESCHEDULED", cancellationToken).ConfigureAwait(false)));
    }

    private async Task<IActionResult> AdvanceAsync(Guid id, DockVisitStep step, string key, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new AdvanceDockVisitCommand(id, step), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, await MessageAsync(key, cancellationToken).ConfigureAwait(false)));
    }
}
