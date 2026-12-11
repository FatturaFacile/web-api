// <copyright file="RebateContributionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Rebates;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Application.Rebates.Contributions;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The marketing, co-marketing and listing contributions planned on a supplier rebate agreement, module "rebates" (Laravel
/// "SupplierProgramController": contributions).
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/rebates")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class RebateContributionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the contributions of an agreement by due date.</summary>
    /// <param name="id">The agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contributions.</returns>
    [HttpGet("agreements/{id:guid}/contributions", Name = "rebates.agreements.contributions.index")]
    [ModuleAccess(RebateAgreementsController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RebateContributionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Index(Guid id, CancellationToken cancellationToken)
    {
        var contributions = await mediator.Send(new ListRebateContributionsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rebates.messages.contributions_retrieved", "Contributions", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(contributions, message));
    }

    /// <summary>
    /// Plans a contribution of the supplier on a due date; the agreement must be a draft or active. Send an "Idempotency-Key" header to
    /// make retries safe.
    /// </summary>
    /// <param name="id">The agreement.</param>
    /// <param name="body">The contribution.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the contribution.</returns>
    [HttpPost("agreements/{id:guid}/contributions", Name = "rebates.agreements.contributions.store")]
    [ModuleAccess(RebateAgreementsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RebateContributionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreateRebateContributionCommand> validator, CancellationToken cancellationToken)
    {
        var command = RebatesPayload.CreateContribution(id, body, validator);
        var contribution = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rebates.messages.contribution_created", "Contribution planned successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(contribution, message));
    }

    /// <summary>Changes a planned contribution. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The contribution.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contribution as it is now.</returns>
    [HttpPut("contributions/{id:guid}", Name = "rebates.contributions.update")]
    [ModuleAccess(RebateAgreementsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RebateContributionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateRebateContributionCommand> validator, CancellationToken cancellationToken)
    {
        var command = RebatesPayload.UpdateContribution(id, body, validator);
        var contribution = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rebates.messages.contribution_updated", "Contribution updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(contribution, message));
    }

    /// <summary>Removes a planned contribution (soft delete). Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The contribution.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204 without content.</returns>
    [HttpDelete("contributions/{id:guid}", Name = "rebates.contributions.destroy")]
    [ModuleAccess(RebateAgreementsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteRebateContributionCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
