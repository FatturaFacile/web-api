// <copyright file="ProcurementLandedCostsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Procurement.LandedCosts;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The landed costs of the active tenant (Laravel "LandedCostController", module "procurement"): freight, duty and other
/// costs allocated to the lines of goods receipts.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ProcurementModule.Route + "/landed-costs")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProcurementLandedCostsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the landed costs, newest cost date first (the "status" filter and the grid protocol).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "procurement.landed-costs.index")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(LandedCostHttp.ReadList(Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.landed_costs_retrieved", "Landed costs retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ProcurementHttp.Envelope(result, message));
    }

    /// <summary>
    /// Creates a draft landed cost and allocates it to the lines of the receipts. Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="body">The landed cost fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created landed cost with its allocations.</returns>
    [HttpPost("", Name = "procurement.landed-costs.store")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LandedCostDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateLandedCostCommand> validator, CancellationToken cancellationToken)
    {
        var command = await LandedCostPayload.Parse(body).EnsureAsync(validator, cancellationToken).ConfigureAwait(false);
        var cost = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.landed_cost_created", "Landed cost created successfully", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("procurement.landed-costs.show", new { id = cost.Id, version = "1" }, ApiResponse.Success(cost, message));
    }

    /// <summary>
    /// Gets a landed cost with its allocations to the receipt lines.
    /// </summary>
    /// <param name="id">The landed cost.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requested landed cost.</returns>
    [HttpGet("{id:guid}", Name = "procurement.landed-costs.show")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<LandedCostDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var cost = await mediator.Send(new GetLandedCostQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.landed_cost_retrieved", "Landed cost retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(cost, message));
    }

    /// <summary>
    /// Posts a draft landed cost: each share is added to its receipt line and receipt. Send an "Idempotency-Key" header to
    /// make retries safe.
    /// </summary>
    /// <param name="id">The landed cost.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The posted landed cost.</returns>
    [HttpPost("{id:guid}/post", Name = "procurement.landed-costs.post")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LandedCostDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Post(Guid id, CancellationToken cancellationToken)
    {
        var cost = await mediator.Send(new PostLandedCostCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.landed_cost_posted", "Landed cost posted successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(cost, message));
    }

    /// <summary>
    /// Cancels a draft landed cost; a posted one cannot be cancelled. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The landed cost.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cancelled landed cost.</returns>
    [HttpPost("{id:guid}/cancel", Name = "procurement.landed-costs.cancel")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LandedCostDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var cost = await mediator.Send(new CancelLandedCostCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.landed_cost_cancelled", "Landed cost cancelled successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(cost, message));
    }
}
