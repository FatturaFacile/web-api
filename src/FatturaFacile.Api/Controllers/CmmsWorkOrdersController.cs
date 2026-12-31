// <copyright file="CmmsWorkOrdersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Cmms;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Cmms.WorkOrders;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>Preventive, predictive and corrective work orders: lifecycle, assignment, checklist, labour and spare parts.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/cmms/work-orders")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CmmsWorkOrdersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "cmms";

    /// <summary>Lists the work orders.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "cmms.work-orders.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CmmsWorkOrderSheetDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var filters = new CmmsWorkOrderFilters
        {
            Type = Text("type"),
            Status = Text("status"),
            Priority = Text("priority"),
            AssetId = Id("asset_id"),
            PlanId = Id("plan_id"),
            AssignedToUserId = Id("assigned_to_user_id"),
            From = Day("from"),
            To = Day("to"),
            Overdue = string.Equals(Text("overdue"), "1", StringComparison.Ordinal) || string.Equals(Text("overdue"), "true", StringComparison.OrdinalIgnoreCase),
            Search = Text("search") ?? Text("q"),
        };
        var result = await mediator.Send(new ListCmmsWorkOrdersQuery(GridRequestReader.Read(Request.Query), filters), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("cmms.message.work_orders", "Work orders", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Deletes a draft work order.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}", Name = "cmms.work-orders.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCmmsWorkOrderCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.work_order_deleted", "Work order deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    /// <summary>Creates a work order.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "cmms.work-orders.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CmmsWorkOrderSheetDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateCmmsWorkOrderCommand> validator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(await CmmsWorkOrderPayload.FieldsAsync(new CreateCmmsWorkOrderCommand(), body, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.work_order_saved", "Work order saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Reports a breakdown.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("breakdown", Name = "cmms.work-orders.breakdown")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CmmsWorkOrderSheetDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Breakdown([FromBody] JsonElement body, [FromServices] IValidator<ReportCmmsBreakdownCommand> validator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(await CmmsWorkOrderPayload.FieldsAsync(new ReportCmmsBreakdownCommand(), body, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.breakdown_reported", "Breakdown reported", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Reads a work order.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "cmms.work-orders.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CmmsWorkOrderSheetDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCmmsWorkOrderQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.work_order", "Work order", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes a work order.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}", Name = "cmms.work-orders.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CmmsWorkOrderSheetDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateCmmsWorkOrderCommand> validator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(await CmmsWorkOrderPayload.FieldsAsync(new UpdateCmmsWorkOrderCommand { Id = id }, body, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.work_order_saved", "Work order saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Moves a work order to another status.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/transition", Name = "cmms.work-orders.transition")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CmmsWorkOrderSheetDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Transition(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<TransitionCmmsWorkOrderCommand> validator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CmmsWorkOrderPayload.Transition(id, body, validator), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.work_order_transitioned", "Work order updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Assigns and schedules a work order.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/assign", Name = "cmms.work-orders.assign")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CmmsWorkOrderSheetDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Assign(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AssignCmmsWorkOrderCommand> validator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(await CmmsWorkOrderPayload.AssignAsync(id, body, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.work_order_assigned", "Work order assigned", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Records the result of a checklist step.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="taskId">The step.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/tasks/{taskId:guid}/result", Name = "cmms.work-orders.tasks.result")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CmmsWorkOrderSheetDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> TaskResult(Guid id, Guid taskId, [FromBody] JsonElement body, [FromServices] IValidator<RecordCmmsTaskResultCommand> validator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CmmsWorkOrderPayload.TaskResult(id, taskId, body, validator), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.task_result_saved", "Result recorded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Starts the labour timer of the current user.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/timer/start", Name = "cmms.work-orders.timer.start")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CmmsWorkOrderSheetDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> TimerStart(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new StartCmmsTimerCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.timer_started", "Timer started", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Stops the labour timer of the current user.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/timer/stop", Name = "cmms.work-orders.timer.stop")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CmmsWorkOrderSheetDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> TimerStop(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new StopCmmsTimerCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.timer_stopped", "Timer stopped", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Books labour by hand.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/time-logs", Name = "cmms.work-orders.time-logs.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CmmsWorkOrderSheetDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> TimeLog(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AddCmmsTimeLogCommand> validator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CmmsWorkOrderPayload.TimeLog(id, body, validator), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.time_log_saved", "Time booked", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Plans a spare part.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/parts", Name = "cmms.work-orders.parts.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CmmsWorkOrderSheetDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AddPart(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AddCmmsWorkOrderPartCommand> validator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(await CmmsWorkOrderPayload.PartAsync(id, body, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.part_saved", "Part planned", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Consumes a planned spare part.</summary>
    /// <param name="id">The work order.</param>
    /// <param name="partId">The planned part.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/parts/{partId:guid}/consume", Name = "cmms.work-orders.parts.consume")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CmmsWorkOrderSheetDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ConsumePart(Guid id, Guid partId, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ConsumeCmmsWorkOrderPartCommand> validator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CmmsWorkOrderPayload.Consume(id, partId, body, validator), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.part_consumed", "Part consumed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private string? Text(string key) => Request.Query[key].ToString() is { Length: > 0 } value ? value : null;

    private Guid? Id(string key) => Guid.TryParse(Text(key), out var id) ? id : null;

    private DateOnly? Day(string key) => DateOnly.TryParse(Text(key), CultureInfo.InvariantCulture, out var day) ? day : null;
}
