// <copyright file="RebateAccrualsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Rebates;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Rebates.Accruals;
using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The accruals of the rebate agreements, module "rebates" (Laravel "AgreementController" and "SupplierProgramController"): the
/// calculation of an active agreement, its accruals and its live progress.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/rebates/agreements/{id:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class RebateAccrualsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Calculates the rebate of an active agreement up to a date (today when not sent) and accrues what was gained since the last accrual:
    /// repeating the calculation is harmless. The body is optional. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The agreement.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="body">The optional JSON body: "as_of".</param>
    /// <returns>The accrual created, if any, and the figures behind it.</returns>
    [HttpPost("calculate", Name = "rebates.agreements.calculate")]
    [ModuleAccess(RebateAgreementsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RebateCalculationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Calculate(Guid id, [FromServices] IValidator<CalculateRebateCommand> validator, CancellationToken cancellationToken, [FromBody] JsonElement? body = null)
    {
        var command = RebatesPayload.Calculate(id, body, validator);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rebates.messages.calculated", "Rebate calculated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the accruals of an agreement, the oldest first.</summary>
    /// <param name="id">The agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accruals.</returns>
    [HttpGet("accruals", Name = "rebates.agreements.accruals")]
    [ModuleAccess(RebateAgreementsController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RebateAccrualDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Accruals(Guid id, CancellationToken cancellationToken)
    {
        var accruals = await mediator.Send(new ListRebateAccrualsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rebates.messages.accruals_retrieved", "Accruals", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(accruals, message));
    }

    /// <summary>
    /// Gets the live position of an agreement: the qualifying volume, the tier it stands in, the rebate earned and accrued, and the
    /// distance to the next tier or to the bonus target. Read only.
    /// </summary>
    /// <param name="id">The agreement.</param>
    /// <param name="asOf">The date as "yyyy-MM-dd"; today when not sent.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The position of the agreement.</returns>
    [HttpGet("progress", Name = "rebates.agreements.progress")]
    [ModuleAccess(RebateAgreementsController.Module)]
    [ProducesResponseType<ApiResponse<RebateProgressDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Progress(Guid id, [FromQuery(Name = "as_of")] string? asOf, CancellationToken cancellationToken)
    {
        var query = new GetRebateProgressQuery(id, asOf);
        var progress = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rebates.messages.progress_retrieved", "Rebate progress", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(progress, message));
    }
}
