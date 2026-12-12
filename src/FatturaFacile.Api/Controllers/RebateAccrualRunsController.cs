// <copyright file="RebateAccrualRunsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Rebates;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Application.Rebates.Runs;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The periodic accrual runs of the supplier rebate agreements, module "rebates" (Laravel "SupplierProgramController"): the list, the run
/// of a period and the reversal of the latest run.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/rebates")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class RebateAccrualRunsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the accrual runs of an agreement with their invoices, the latest period first.</summary>
    /// <param name="id">The agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The runs.</returns>
    [HttpGet("agreements/{id:guid}/accrual-runs", Name = "rebates.agreements.accrual-runs.index")]
    [ModuleAccess(RebateAgreementsController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RebateAccrualRunDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Index(Guid id, CancellationToken cancellationToken)
    {
        var runs = await mediator.Send(new ListRebateAccrualRunsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rebates.messages.runs_retrieved", "Accrual runs", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(runs, message));
    }

    /// <summary>
    /// Runs the accrual of a supplier agreement for one period (the month or quarter of the end date, or the given start for a custom
    /// frequency): it accrues what the rebate gained since the previous runs, attributes the qualifying invoices to the run and books the
    /// accrual when the agreement has its two accounts. A period already covered by a posted run returns that run. The body is optional.
    /// Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The agreement.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="body">The optional JSON body: "period_end" and "period_start".</param>
    /// <returns>201 with the run.</returns>
    [HttpPost("agreements/{id:guid}/accrual-runs", Name = "rebates.agreements.accrual-runs.store")]
    [ModuleAccess(RebateAgreementsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RebateAccrualRunDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(Guid id, [FromServices] IValidator<CreateRebateAccrualRunCommand> validator, CancellationToken cancellationToken, [FromBody] JsonElement? body = null)
    {
        var command = RebatesPayload.CreateRun(id, body, validator);
        var run = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rebates.messages.run_created", "Accrual run posted successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(run, message));
    }

    /// <summary>
    /// Reverses the latest posted run of an agreement while none of its accruals is settled: the accruals are cancelled, the contributions
    /// they booked are planned again and the ledger entry is reversed. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The run.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="body">The JSON body: "reason".</param>
    /// <returns>The run as it is now.</returns>
    [HttpPost("accrual-runs/{id:guid}/reverse", Name = "rebates.accrual-runs.reverse")]
    [ModuleAccess(RebateAgreementsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RebateAccrualRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reverse(Guid id, [FromServices] IValidator<ReverseRebateAccrualRunCommand> validator, CancellationToken cancellationToken, [FromBody] JsonElement? body = null)
    {
        var command = RebatesPayload.ReverseRun(id, body, validator);
        var run = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rebates.messages.run_reversed", "Accrual run reversed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(run, message));
    }
}
