// <copyright file="RebateSettlementsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Rebates;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Application.Rebates.Settlements;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The settlements and the dashboard of the rebates, module "rebates" (Laravel "AgreementController::settle" and
/// "SettlementController"): the settlement of the open accruals of an agreement, the list of the settlements and the totals.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/rebates")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class RebateSettlementsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Settles the open accruals of an agreement: a customer agreement issues a credit note for the total at the given VAT rate, a supplier
    /// agreement records the claim. The body is optional for a supplier agreement. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The agreement.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="body">The optional JSON body: "tax_rate", "settled_on" and "notes".</param>
    /// <returns>201 with the settlement and the accruals it settled.</returns>
    [HttpPost("agreements/{id:guid}/settle", Name = "rebates.agreements.settle")]
    [ModuleAccess(RebateAgreementsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RebateSettlementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Settle(Guid id, [FromServices] IValidator<SettleRebateCommand> validator, CancellationToken cancellationToken, [FromBody] JsonElement? body = null)
    {
        var command = RebatesPayload.Settle(id, body, validator);
        var settlement = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rebates.messages.settled", "Rebate settled successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(settlement, message));
    }

    /// <summary>Lists the settlements, the latest first.</summary>
    /// <param name="agreementId">The agreement to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of settlements, or the distinct values of a column.</returns>
    [HttpGet("settlements", Name = "rebates.settlements.index")]
    [ModuleAccess(RebateAgreementsController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RebateSettlementDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery(Name = "agreement_id")] string? agreementId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRebateSettlementsQuery(GridRequestReader.Read(Request.Query), agreementId), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("rebates.messages.settlements_retrieved", "Rebate settlements", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Gets the totals of the module: the agreements by status, the rebate accrued and not settled and the rebate settled per direction, the
    /// promotions by state and the agreements about to end.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The totals.</returns>
    [HttpGet("dashboard", Name = "rebates.dashboard")]
    [ModuleAccess(RebateAgreementsController.Module)]
    [ProducesResponseType<ApiResponse<RebateDashboardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken)
    {
        var totals = await mediator.Send(new GetRebateDashboardQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rebates.messages.dashboard_retrieved", "Rebates dashboard", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(totals, message));
    }
}
