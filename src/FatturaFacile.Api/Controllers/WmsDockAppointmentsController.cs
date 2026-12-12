// <copyright file="WmsDockAppointmentsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Wms;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Wms.DockAppointments;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The dock appointments of the company, module "wms" (Laravel "DockAppointmentController" and "DockAppointmentActionController"):
/// list, book, show, change and delete, and the check-in, completion, cancellation and no-show of a booking.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/dock-appointments")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsDockAppointmentsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the dock appointments by start.</summary>
    /// <param name="filters">The filters: warehouse, door, direction, status, period and search.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of appointments, or the distinct values of a column.</returns>
    [HttpGet("", Name = "wms.dock-appointments.index")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DockAppointmentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Index([FromQuery] DockAppointmentFilterQuery filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return ListAsync(filters, cancellationToken);
    }

    /// <summary>
    /// Books a carrier slot on a dock door of the company: the door must be active, serve the direction and be free in the slot. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The appointment.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the appointment.</returns>
    [HttpPost("", Name = "wms.dock-appointments.store")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DockAppointmentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateDockAppointmentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPayload.CreateDockAppointmentAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var appointment = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.dock_appointment_created", "Dock appointment created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(appointment, message));
    }

    /// <summary>Shows a dock appointment with its door.</summary>
    /// <param name="id">The appointment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The appointment with its door.</returns>
    [HttpGet("{id:guid}", Name = "wms.dock-appointments.show")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<DockAppointmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var appointment = await mediator.Send(new GetDockAppointmentQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.dock_appointment_retrieved", "Dock appointment retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(appointment, message));
    }

    /// <summary>
    /// Changes a scheduled dock appointment; a field that is not sent stays as it is and the door never changes. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The appointment.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The appointment as it is now.</returns>
    [HttpPut("{id:guid}", Name = "wms.dock-appointments.update")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DockAppointmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateDockAppointmentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPayload.UpdateDockAppointmentAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var appointment = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.dock_appointment_updated", "Dock appointment updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(appointment, message));
    }

    /// <summary>
    /// Deletes a dock appointment (soft delete) unless the carrier already checked in. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The appointment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204 without content.</returns>
    [HttpDelete("{id:guid}", Name = "wms.dock-appointments.destroy")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteDockAppointmentCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Records that the carrier of a scheduled appointment arrived. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The appointment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The appointment as it is now.</returns>
    [HttpPost("{id:guid}/check-in", Name = "wms.dock-appointments.check-in")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DockAppointmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> CheckIn(Guid id, CancellationToken cancellationToken) =>
        ActAsync(id, DockAppointmentAction.CheckIn, "wms.messages.dock_appointment_checked_in", "Dock appointment checked in", cancellationToken);

    /// <summary>Records that the carrier of a checked-in appointment is done. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The appointment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The appointment as it is now.</returns>
    [HttpPost("{id:guid}/complete", Name = "wms.dock-appointments.complete")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DockAppointmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Complete(Guid id, CancellationToken cancellationToken) =>
        ActAsync(id, DockAppointmentAction.Complete, "wms.messages.dock_appointment_completed", "Dock appointment completed", cancellationToken);

    /// <summary>Cancels a scheduled appointment. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The appointment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The appointment as it is now.</returns>
    [HttpPost("{id:guid}/cancel", Name = "wms.dock-appointments.cancel")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DockAppointmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken) =>
        ActAsync(id, DockAppointmentAction.Cancel, "wms.messages.dock_appointment_cancelled", "Dock appointment cancelled", cancellationToken);

    /// <summary>
    /// Records that the carrier of a scheduled appointment never came, once the slot has started. Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="id">The appointment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The appointment as it is now.</returns>
    [HttpPost("{id:guid}/no-show", Name = "wms.dock-appointments.no-show")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DockAppointmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> NoShow(Guid id, CancellationToken cancellationToken) =>
        ActAsync(id, DockAppointmentAction.NoShow, "wms.messages.dock_appointment_no_show", "Dock appointment marked as no-show", cancellationToken);

    private async Task<IActionResult> ListAsync(DockAppointmentFilterQuery filters, CancellationToken cancellationToken)
    {
        var query = new ListDockAppointmentsQuery(GridRequestReader.Read(Request.Query), filters.WarehouseId, filters.DockDoorId, filters.Direction, filters.Status, filters.From, filters.To, filters.Search);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("wms.messages.dock_appointments_retrieved", "Dock appointments", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    private async Task<IActionResult> ActAsync(Guid id, DockAppointmentAction action, string key, string fallback, CancellationToken cancellationToken)
    {
        var appointment = await mediator.Send(new ActOnDockAppointmentCommand(id, action), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(appointment, message));
    }
}
