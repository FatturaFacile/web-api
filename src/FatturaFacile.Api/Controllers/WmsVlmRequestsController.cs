// <copyright file="WmsVlmRequestsController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.Wms.VlmRequests;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The pick, put-away and inventory requests to the vertical lift modules of the active company, module "wms" (Laravel
/// "VlmRequestController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/vlm")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsVlmRequestsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the requests sent to the lifts, newest first.</summary>
    /// <param name="vlmDeviceId">The lift to keep.</param>
    /// <param name="status">The status to keep.</param>
    /// <param name="requestType">The type to keep.</param>
    /// <param name="pickingTaskId">The pick task to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of requests, or the distinct values of a column.</returns>
    [HttpGet("requests", Name = "wms.vlm.requests.index")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<VlmRequestDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "vlm_device_id")] string? vlmDeviceId,
        [FromQuery(Name = "status")] string? status,
        [FromQuery(Name = "request_type")] string? requestType,
        [FromQuery(Name = "picking_task_id")] string? pickingTaskId,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListVlmRequestsQuery(GridRequestReader.Read(Request.Query), vlmDeviceId, status, requestType, pickingTaskId), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("wms.messages.vlm_requests_retrieved", "Lift requests", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Asks a lift to bring a tray to its bay for a pick, a put-away or an inventory count. The request is sent to the gateway at once;
    /// a gateway failure is kept on the request (status "failed") and can be retried. Send an "Idempotency-Key" header to make retries
    /// safe.
    /// </summary>
    /// <param name="id">The lift.</param>
    /// <param name="body">The request.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the request.</returns>
    [HttpPost("devices/{id:guid}/requests", Name = "wms.vlm.devices.requests.store")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<VlmRequestDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SubmitVlmRequestCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsVlmPayload.SubmitRequestAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var made = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.vlm_request_created", "Lift request sent", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(made, message));
    }

    /// <summary>Reads a lift request.</summary>
    /// <param name="id">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request found.</returns>
    [HttpGet("requests/{id:guid}", Name = "wms.vlm.requests.show")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<VlmRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var made = await mediator.Send(new GetVlmRequestQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.vlm_request_retrieved", "Lift request retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(made, message));
    }

    /// <summary>Reads the state of the request from the gateway and applies it. A closed request is returned unchanged.</summary>
    /// <param name="id">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request found.</returns>
    [HttpPost("requests/{id:guid}/poll", Name = "wms.vlm.requests.poll")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<VlmRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Poll(Guid id, CancellationToken cancellationToken)
    {
        var made = await mediator.Send(new PollVlmRequestCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.vlm_request_polled", "Lift request status read", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(made, message));
    }

    /// <summary>Withdraws an open request at the gateway and closes it here.</summary>
    /// <param name="id">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request found.</returns>
    [HttpPost("requests/{id:guid}/cancel", Name = "wms.vlm.requests.cancel")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<VlmRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var made = await mediator.Send(new CancelVlmRequestCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.vlm_request_cancelled", "Lift request cancelled", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(made, message));
    }

    /// <summary>Sends a failed request to the gateway again.</summary>
    /// <param name="id">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request found.</returns>
    [HttpPost("requests/{id:guid}/retry", Name = "wms.vlm.requests.retry")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<VlmRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Retry(Guid id, CancellationToken cancellationToken)
    {
        var made = await mediator.Send(new RetryVlmRequestCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.vlm_request_retried", "Lift request sent again", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(made, message));
    }

    /// <summary>
    /// Sends the open stops of a pick task that sit in a zone served by a lift to that lift, one tray request per stop. Stops that
    /// already have an open or completed request are skipped. The same happens automatically when the task is started.
    /// </summary>
    /// <param name="taskId">The pick task.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requests made now.</returns>
    [HttpPost("picking-tasks/{taskId:guid}/dispatch", Name = "wms.vlm.picking-tasks.dispatch")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<VlmRequestDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Dispatch(Guid taskId, CancellationToken cancellationToken)
    {
        var made = await mediator.Send(new DispatchPickingTaskToVlmCommand(taskId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.vlm_picking_task_dispatched", "Pick task sent to the lifts", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(made, message));
    }
}
