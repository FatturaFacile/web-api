// <copyright file="FiscalSessionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.FiscalRetail;
using FatturaFacile.Application.PointOfSale;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Cash drawer movements and X and Z reports of the cash sessions.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fiscal-retail/pos")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
[ModuleAccess(FiscalRetailModule.Name)]
public sealed class FiscalSessionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Gets the drawer movements of a session with the drawer summary.</summary>
    /// <param name="id">The session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("sessions/{id:guid}/cash-movements", Name = "api.v1.fiscal-retail.pos.cash-movements.index")]
    [ProducesResponseType<ApiResponse<RetailCashDrawerDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Movements(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRetailCashMovementsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.cash_movements_retrieved", "Cash movements retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Records a pay-in, a pay-out or a safe drop.</summary>
    /// <param name="id">The session.</param>
    /// <param name="body">The movement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("sessions/{id:guid}/cash-movements", Name = "api.v1.fiscal-retail.pos.cash-movements.store")]
    [ModuleAccess(FiscalRetailModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RetailCashMovementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<RetailCashMovementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Record(Guid id, [FromBody] RecordRetailCashMovementCommand body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return RecordCoreAsync(id, body, cancellationToken);
    }

    /// <summary>Gets the X report of an open session.</summary>
    /// <param name="id">The session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("sessions/{id:guid}/x-report", Name = "api.v1.fiscal-retail.pos.x-report")]
    [ProducesResponseType<ApiResponse<RetailXReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> XReport(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRetailXReportQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.report_retrieved", "Report retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Gets the Z report of a closed session.</summary>
    /// <param name="id">The session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("sessions/{id:guid}/z-report", Name = "api.v1.fiscal-retail.pos.z-report")]
    [ProducesResponseType<ApiResponse<RetailZReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ZReport(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRetailZReportQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.report_retrieved", "Report retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the Z reports, newest first.</summary>
    /// <param name="from">The first business day.</param>
    /// <param name="to">The last business day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("z-reports", Name = "api.v1.fiscal-retail.pos.z-reports.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PosZReportDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ZReports([FromQuery] string? from, [FromQuery] string? to, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRetailZReportsQuery(GridRequestReader.Read(Request.Query), from, to), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("fiscal_retail.report_retrieved", "Report retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    private async Task<IActionResult> RecordCoreAsync(Guid id, RecordRetailCashMovementCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body with { SessionId = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.cash_movement_recorded", "Cash movement recorded.", cancellationToken).ConfigureAwait(false);
        return StatusCode(result.Created ? StatusCodes.Status201Created : StatusCodes.Status200OK, ApiResponse.Success(result.Movement, message));
    }
}
