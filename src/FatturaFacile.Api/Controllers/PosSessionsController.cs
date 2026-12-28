// <copyright file="PosSessionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.PointOfSale;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Cashier shifts and the cash drawer.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/pos-terminal")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
[ModuleAccess(PosModule.Name)]
public sealed class PosSessionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the shifts, newest first.</summary>
    /// <param name="posTerminalId">The till filter.</param>
    /// <param name="status">The status filter.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("sessions", Name = "api.v1.pos-terminal.sessions.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PosSessionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery(Name = "pos_terminal_id")] Guid? posTerminalId, [FromQuery] string? status, [FromQuery] int? page, [FromQuery(Name = "per_page")] int? perPage, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPosSessionsQuery(posTerminalId, status, page, perPage), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pos_terminal.listed", "POS data retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result, message));
    }

    /// <summary>The shift holding a till, or null.</summary>
    /// <param name="posTerminalId">The till.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("sessions/current", Name = "api.v1.pos-terminal.sessions.current")]
    [ProducesResponseType<ApiResponse<PosSessionDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Current([FromQuery(Name = "pos_terminal_id")] Guid? posTerminalId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCurrentPosSessionQuery(posTerminalId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pos_terminal.listed", "POS data retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Shows a shift.</summary>
    /// <param name="id">The shift.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("sessions/{id:guid}", Name = "api.v1.pos-terminal.sessions.show")]
    [ProducesResponseType<ApiResponse<PosSessionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPosSessionQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pos_terminal.listed", "POS data retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Opens a shift with the opening cash float.</summary>
    /// <param name="body">The till and the float.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("sessions", Name = "api.v1.pos-terminal.sessions.store")]
    [ModuleAccess(PosModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PosSessionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] OpenPosSessionCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pos_terminal.session_opened", "Cashier session opened.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Starts the blind closure of a shift.</summary>
    /// <param name="id">The shift.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("sessions/{id:guid}/begin-closing", Name = "api.v1.pos-terminal.sessions.begin-closing")]
    [ModuleAccess(PosModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PosSessionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> BeginClosing(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new BeginPosSessionClosingCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pos_terminal.closing_started", "Closing control started: count the cash drawer.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the drawer movements of a shift.</summary>
    /// <param name="id">The shift.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("sessions/{id:guid}/cash-movements", Name = "api.v1.pos-terminal.sessions.cash-movements.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PosCashMovementDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CashMovements(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPosCashMovementsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pos_terminal.listed", "POS data retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Records cash in, cash out or a safe drop, once per client key (200 when already recorded).</summary>
    /// <param name="id">The shift.</param>
    /// <param name="body">The movement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("sessions/{id:guid}/cash-movements", Name = "api.v1.pos-terminal.sessions.cash-movements.store")]
    [ModuleAccess(PosModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PosCashMovementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<PosCashMovementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> RecordCashMovement(Guid id, [FromBody] RecordPosCashMovementCommand body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return RecordCashMovementCoreAsync(id, body, cancellationToken);
    }

    private async Task<IActionResult> RecordCashMovementCoreAsync(Guid id, RecordPosCashMovementCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body with { SessionId = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pos_terminal.cash_movement_saved", "Cash movement recorded.", cancellationToken).ConfigureAwait(false);
        return StatusCode(result.Created ? StatusCodes.Status201Created : StatusCodes.Status200OK, ApiResponse.Success(result.Movement, message));
    }
}
