// <copyright file="QualityMaintenanceWorkOrdersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.QualityMaintenance;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AssetManagement.Maintenance;
using FatturaFacile.Application.QualityMaintenance.WorkOrders;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>Maintenance work orders for the technicians.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/qmc/work-orders")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class QualityMaintenanceWorkOrdersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "quality_maintenance";

    /// <summary>Lists the work orders; group_by=status answers the board.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "qmc.work-orders.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<QmcWorkOrderDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var filters = new QmcWorkOrderFilters
        {
            Priority = Text("priority"),
            AssetId = Id("asset_id"),
            Kind = Text("kind"),
            Status = Text("status"),
            AssigneeId = Id("assignee_id"),
            From = Date("from"),
            To = Date("to"),
            Overdue = Flag("overdue"),
            Search = Text("q"),
        };
        var message = await messages.TranslateAsync("qmc.message.work_orders", "Work orders", cancellationToken).ConfigureAwait(false);
        if (string.Equals(Text("group_by"), "status", StringComparison.Ordinal))
        {
            var board = await mediator.Send(new GetQmcWorkOrderBoardQuery(filters), cancellationToken).ConfigureAwait(false);
            return Ok(ApiResponse.Success(board, message));
        }

        var result = await mediator.Send(new ListQmcWorkOrdersQuery(GridRequestReader.Read(Request.Query), filters), cancellationToken).ConfigureAwait(false);
        return Ok(result.IsValues ? ApiResponse.Values(result.Values!) : ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Reads a work order.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "qmc.work-orders.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<QmcWorkOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetQmcWorkOrderQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.work_order", "Work order", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Opens a work order.</summary>
    /// <param name="body">The fields.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "qmc.work-orders.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QmcWorkOrderDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateQmcWorkOrderCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QmcWorkOrderPayload.CreationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.work_order_created", "Work order created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes the failure analysis, technicians and planning.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="body">The fields.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}/details", Name = "qmc.work-orders.details")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QmcWorkOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateDetails(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateQmcWorkOrderDetailsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QmcWorkOrderPayload.ChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.work_order_saved", "Work order saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Starts a work order.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="body">The fields.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/start", Name = "qmc.work-orders.start")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QmcWorkOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Start(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(QmcWorkOrderPayload.Start(id, body ?? default), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.work_order_started", "Work order started", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Marks a task done or not done.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="taskId">The task.</param>
    /// <param name="body">The fields.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/tasks/{taskId:guid}/toggle", Name = "qmc.work-orders.toggle-task")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QmcWorkOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ToggleTask(Guid id, Guid taskId, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(QmcWorkOrderPayload.Toggle(id, taskId, body ?? default), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.task_toggled", "Task updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Issues a spare part to a work order.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="body">The fields.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/parts", Name = "qmc.work-orders.parts")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QmcWorkOrderDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ConsumePart(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ConsumeWorkOrderPartCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QmcWorkOrderPayload.PartAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.part_consumed", "Spare part issued", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Logs minutes of downtime.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="body">The fields.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/downtime", Name = "qmc.work-orders.downtime")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QmcWorkOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> LogDowntime(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<LogQmcWorkOrderDowntimeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QmcWorkOrderPayload.DowntimeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.downtime_logged", "Downtime logged", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Puts a work order on hold waiting for parts.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/wait-parts", Name = "qmc.work-orders.wait-parts")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QmcWorkOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> WaitParts(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new WaitQmcWorkOrderPartsCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.work_order_waiting_parts", "Work order waiting for parts", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Completes a work order.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="body">The fields.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/complete", Name = "qmc.work-orders.complete")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QmcWorkOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Complete(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<CompleteQmcWorkOrderCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QmcWorkOrderPayload.CompletionAsync(id, body ?? default, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.work_order_completed", "Work order completed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Verifies a completed work order.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/verify", Name = "qmc.work-orders.verify")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QmcWorkOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Verify(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new VerifyQmcWorkOrderCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.work_order_verified", "Work order verified", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Cancels a work order without issued parts.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="body">The fields.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/cancel", Name = "qmc.work-orders.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QmcWorkOrderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(QmcWorkOrderPayload.Cancellation(id, body ?? default), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.work_order_cancelled", "Work order cancelled", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private string? Text(string key) => Request.Query[key].ToString() is { Length: > 0 } value ? value : null;

    private Guid? Id(string key) => Guid.TryParse(Text(key), out var id) ? id : null;

    private DateOnly? Date(string key) => DateOnly.TryParse(Text(key), CultureInfo.InvariantCulture, out var date) ? date : null;

    private bool Flag(string key) => string.Equals(Text(key), "1", StringComparison.Ordinal) || string.Equals(Text(key), "true", StringComparison.OrdinalIgnoreCase);
}
