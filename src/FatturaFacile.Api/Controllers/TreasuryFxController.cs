// <copyright file="TreasuryFxController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Treasury;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Treasury.FxRisk;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The exchange risk, module "treasury" (Laravel "FxRiskController").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/treasury/fx")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TreasuryFxController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = TreasuryMovementsController.Module;

    /// <summary>Computes the currency exposure at a day, answered as a bare object keyed by currency (no envelope).</summary>
    /// <param name="asOfDate">The day, today when left out.</param>
    /// <param name="companyId">The company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The positions by currency.</returns>
    [HttpGet("exposure", Name = "treasury.fx.exposure")]
    [ModuleAccess(Module)]
    [ProducesResponseType<IReadOnlyDictionary<string, FxPositionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Exposure([FromQuery(Name = "as_of_date")] string? asOfDate, [FromQuery(Name = "company_id")] string? companyId, CancellationToken cancellationToken) =>
        Ok(await mediator.Send(new ComputeFxExposureCommand(asOfDate, companyId), cancellationToken).ConfigureAwait(false));

    /// <summary>
    /// Revalues every active foreign currency bank account at the period end and posts the unrealised differences, once per account and
    /// period end. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The period end and the optional currency.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the revaluations.</returns>
    [HttpPost("revalue", Name = "treasury.fx.revalue")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BankFxRevaluationDto>>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Revalue([FromBody] JsonElement body, [FromServices] IValidator<RevalueBankFxCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TreasuryFlowsPayload.RevalueAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("treasury.messages.fx_revaluation_posted", "FX revaluation posted", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}
