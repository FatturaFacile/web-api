// <copyright file="PosReportsController.cs" company="Fattura Facile">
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

/// <summary>X reports, shift closure and Z reports.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/pos-terminal")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
[ModuleAccess(PosModule.Name)]
public sealed class PosReportsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The totals of a shift without closing it.</summary>
    /// <param name="id">The shift.</param>
    /// <param name="blind">Whether to hide the expected cash.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("sessions/{id:guid}/x-report", Name = "api.v1.pos-terminal.sessions.x-report")]
    [ProducesResponseType<ApiResponse<PosXReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> XReport(Guid id, [FromQuery] bool blind, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPosXReportQuery(id, blind), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pos_terminal.listed", "POS data retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Closes a shift with the counted cash, seals the Z report and books it; a closed shift returns its report.</summary>
    /// <param name="id">The shift.</param>
    /// <param name="body">The count.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("sessions/{id:guid}/close", Name = "api.v1.pos-terminal.sessions.close")]
    [ModuleAccess(PosModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PosCloseResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Close(Guid id, [FromBody] ClosePosSessionCommand body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return CloseCoreAsync(id, body, cancellationToken);
    }

    /// <summary>Lists the Z reports, newest first.</summary>
    /// <param name="posTerminalId">The till filter.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("z-reports", Name = "api.v1.pos-terminal.z-reports.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PosZReportDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery(Name = "pos_terminal_id")] Guid? posTerminalId, [FromQuery] int? page, [FromQuery(Name = "per_page")] int? perPage, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPosZReportsQuery(posTerminalId, page, perPage), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pos_terminal.listed", "POS data retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result, message));
    }

    /// <summary>Shows a Z report.</summary>
    /// <param name="id">The report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("z-reports/{id:guid}", Name = "api.v1.pos-terminal.z-reports.show")]
    [ProducesResponseType<ApiResponse<PosZReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPosZReportQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pos_terminal.listed", "POS data retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> CloseCoreAsync(Guid id, ClosePosSessionCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body with { SessionId = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pos_terminal.session_closed", "Cashier session closed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
