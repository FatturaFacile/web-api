// <copyright file="ReturnableItemOperationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.ReturnableItems;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Sanitation cycles and pickup requests, module "rti".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/rti")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ReturnableItemOperationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = ReturnableItemsController.Module;

    /// <summary>The units waiting for sanitation or inspection.</summary>
    /// <param name="status">Status filter.</param>
    /// <param name="typeId">Container type filter.</param>
    /// <param name="dueWithinDays">Inspections due within this number of days, 30 by default.</param>
    /// <param name="page">Page number, from 1.</param>
    /// <param name="perPage">Rows per page, 25 by default and at most 200.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpGet("sanitation/queue", Name = "rti.sanitation.queue")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Queue(
        [FromQuery] string? status,
        [FromQuery(Name = "rti_container_type_id")] Guid? typeId,
        [FromQuery(Name = "due_within_days")] int? dueWithinDays,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListRtiSanitationQueueQuery(status, typeId, dueWithinDays, page ?? 1, perPage ?? 25), cancellationToken).ConfigureAwait(false)));

    /// <summary>The cycles.</summary>
    /// <param name="status">Status filter.</param>
    /// <param name="unitId">Serialized unit filter.</param>
    /// <param name="page">Page number, from 1.</param>
    /// <param name="perPage">Rows per page, 25 by default and at most 200.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpGet("sanitation/cycles", Name = "rti.sanitation.cycles.index")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Cycles(
        [FromQuery] string? status,
        [FromQuery(Name = "rti_serialized_unit_id")] Guid? unitId,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListRtiCyclesQuery(status, unitId, page ?? 1, perPage ?? 25), cancellationToken).ConfigureAwait(false)));

    /// <summary>Opens a cycle.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the response envelope.</returns>
    [HttpPost("sanitation/cycles", Name = "rti.sanitation.cycles.open")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> Open([FromBody] RtiOpenCycleInput input, CancellationToken cancellationToken) =>
        await AnswerAsync(StatusCodes.Status201Created, await mediator.Send(new OpenRtiCycleCommand(input), cancellationToken).ConfigureAwait(false), "cycle_opened", cancellationToken).ConfigureAwait(false);

    /// <summary>Starts a cycle.</summary>
    /// <param name="id">The record identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpPost("sanitation/cycles/{id:guid}/start", Name = "rti.sanitation.cycles.start")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> Start(Guid id, CancellationToken cancellationToken) =>
        await AnswerAsync(StatusCodes.Status200OK, await mediator.Send(new StartRtiCycleCommand(id), cancellationToken).ConfigureAwait(false), "cycle_started", cancellationToken).ConfigureAwait(false);

    /// <summary>Records the outcome.</summary>
    /// <param name="id">The record identifier.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpPost("sanitation/cycles/{id:guid}/complete", Name = "rti.sanitation.cycles.complete")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> Complete(Guid id, [FromBody] RtiCompleteCycleInput input, CancellationToken cancellationToken) =>
        await AnswerAsync(StatusCodes.Status200OK, await mediator.Send(new CompleteRtiCycleCommand(id, input), cancellationToken).ConfigureAwait(false), "cycle_completed", cancellationToken).ConfigureAwait(false);

    /// <summary>The pickup requests.</summary>
    /// <param name="status">Status filter.</param>
    /// <param name="openOnly">Only the rows still open.</param>
    /// <param name="counterpartyType">Counterparty kind: customer, supplier or carrier.</param>
    /// <param name="counterpartyId">Counterparty contact identifier.</param>
    /// <param name="page">Page number, from 1.</param>
    /// <param name="perPage">Rows per page, 25 by default and at most 200.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpGet("pickup-requests", Name = "rti.pickup-requests.index")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Pickups(
        [FromQuery] string? status,
        [FromQuery(Name = "open_only")] bool? openOnly,
        [FromQuery(Name = "counterparty_type")] string? counterpartyType,
        [FromQuery(Name = "counterparty_id")] Guid? counterpartyId,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListRtiPickupsQuery(status, openOnly, counterpartyType, counterpartyId, page ?? 1, perPage ?? 25), cancellationToken).ConfigureAwait(false)));

    /// <summary>One pickup request.</summary>
    /// <param name="id">The record identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpGet("pickup-requests/{id:guid}", Name = "rti.pickup-requests.show")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module)]
    public async Task<IActionResult> Pickup(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetRtiPickupQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Records a request.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the response envelope.</returns>
    [HttpPost("pickup-requests", Name = "rti.pickup-requests.store")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> StorePickup([FromBody] RtiPickupInput input, CancellationToken cancellationToken) =>
        await AnswerAsync(StatusCodes.Status201Created, await mediator.Send(new CreateRtiPickupCommand(input), cancellationToken).ConfigureAwait(false), "pickup_saved", cancellationToken).ConfigureAwait(false);

    /// <summary>Puts a request on a route.</summary>
    /// <param name="id">The record identifier.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpPost("pickup-requests/{id:guid}/schedule", Name = "rti.pickup-requests.schedule")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> Schedule(Guid id, [FromBody] RtiScheduleInput input, CancellationToken cancellationToken) =>
        await AnswerAsync(StatusCodes.Status200OK, await mediator.Send(new ScheduleRtiPickupCommand(id, input), cancellationToken).ConfigureAwait(false), "pickup_scheduled", cancellationToken).ConfigureAwait(false);

    /// <summary>Closes a request.</summary>
    /// <param name="id">The record identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpPost("pickup-requests/{id:guid}/complete", Name = "rti.pickup-requests.complete")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> CompletePickup(Guid id, CancellationToken cancellationToken) =>
        await AnswerAsync(StatusCodes.Status200OK, await mediator.Send(new CompleteRtiPickupCommand(id), cancellationToken).ConfigureAwait(false), "pickup_completed", cancellationToken).ConfigureAwait(false);

    /// <summary>Cancels a request.</summary>
    /// <param name="id">The record identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the response envelope.</returns>
    [HttpPost("pickup-requests/{id:guid}/cancel", Name = "rti.pickup-requests.cancel")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> CancelPickup(Guid id, CancellationToken cancellationToken) =>
        await AnswerAsync(StatusCodes.Status200OK, await mediator.Send(new CancelRtiPickupCommand(id), cancellationToken).ConfigureAwait(false), "pickup_cancelled", cancellationToken).ConfigureAwait(false);

    private async Task<IActionResult> AnswerAsync<T>(int status, T data, string key, CancellationToken cancellationToken) =>
        StatusCode(status, ApiResponse.Success(data, await messages.TranslateAsync("RTI.MSG." + key, "Operation successful", cancellationToken).ConfigureAwait(false)));
}
