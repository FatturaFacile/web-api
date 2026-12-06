// <copyright file="ProcurementThreeWayMatchController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Procurement.ThreeWayMatching;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The three-way match of an order, a receipt and an invoice amount (Laravel "ThreeWayMatchController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ProcurementModule.Route + "/three-way-match")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProcurementThreeWayMatchController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the evaluated matches, the newest first.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page of matches.</returns>
    [HttpGet("", Name = "procurement.three-way-match.index")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(InvoiceMatchingHttp.ReadThreeWay(Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.three_way_matches_retrieved", "Three-way matches retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ProcurementHttp.Envelope(result, message));
    }

    /// <summary>
    /// Evaluates the match of an order, a receipt and an invoice amount. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The match.</returns>
    [HttpPost("execute", Name = "procurement.three-way-match.execute")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ThreeWayMatchLogDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Execute([FromBody] JsonElement body, [FromServices] IValidator<ExecuteThreeWayMatchCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ThreeWayMatchPayload.Parse(body).EnsureExecuteAsync(validator, cancellationToken).ConfigureAwait(false);
        var match = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.three_way_match_executed", "Three-way match executed successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(match, message));
    }

    /// <summary>
    /// Approves the variance of a match that is outside the tolerance. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The match of the route.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The match.</returns>
    [HttpPost("{id:guid}/approve-variance", Name = "procurement.three-way-match.approve-variance")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ThreeWayMatchLogDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ApproveVariance(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ApproveThreeWayVarianceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ThreeWayMatchPayload.Parse(body).EnsureApprovalAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var match = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.three_way_variance_approved", "Variance approved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(match, message));
    }
}
