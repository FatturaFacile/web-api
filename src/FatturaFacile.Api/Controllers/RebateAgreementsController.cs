// <copyright file="RebateAgreementsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Rebates;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Rebates.Agreements;
using FatturaFacile.Application.Rebates.Common;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The volume rebate agreements with customers and suppliers, module "rebates" (Laravel "AgreementController"): the list, the creation
/// with the scale of tiers, one agreement, its change, its deletion while a draft, and its activation and closure.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/rebates/agreements")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class RebateAgreementsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = "rebates";

    /// <summary>Lists the rebate agreements, the latest start first, with their tiers.</summary>
    /// <param name="direction">The direction to keep ("sales" or "purchase").</param>
    /// <param name="status">The status to keep.</param>
    /// <param name="contactId">The customer or supplier to keep.</param>
    /// <param name="search">Part of the code or the name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of agreements, or the distinct values of a column.</returns>
    [HttpGet("", Name = "rebates.agreements.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RebateAgreementDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "direction")] string? direction,
        [FromQuery(Name = "status")] string? status,
        [FromQuery(Name = "contact_id")] string? contactId,
        [FromQuery(Name = "search")] string? search,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRebateAgreementsQuery(GridRequestReader.Read(Request.Query), direction, status, contactId, search), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("rebates.messages.agreements_retrieved", "Rebate agreements", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates a draft agreement with its scale of tiers. Retroactive: the rate of the highest tier reached applies to the whole volume;
    /// incremental: every band of volume earns the rate of its own tier. The code is unique in the company. Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="body">The agreement.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the agreement.</returns>
    [HttpPost("", Name = "rebates.agreements.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RebateAgreementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateRebateAgreementCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RebatesPayload.CreateAgreementAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var agreement = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rebates.messages.agreement_created", "Rebate agreement created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(agreement, message));
    }

    /// <summary>Shows an agreement with its tiers and contributions.</summary>
    /// <param name="id">The agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The agreement as it is now.</returns>
    [HttpGet("{id:guid}", Name = "rebates.agreements.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<RebateAgreementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var agreement = await mediator.Send(new GetRebateAgreementQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rebates.messages.agreement_retrieved", "Rebate agreement retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(agreement, message));
    }

    /// <summary>
    /// Changes an agreement. A draft is freely editable (the tiers are replaced as a whole when sent); once active only the name, the
    /// notes, the end date, the accrual frequency and the accounts can change. Send the "version" you read to detect concurrent edits.
    /// Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The agreement.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The agreement as it is now.</returns>
    [HttpPut("{id:guid}", Name = "rebates.agreements.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RebateAgreementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateRebateAgreementCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RebatesPayload.UpdateAgreementAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var agreement = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rebates.messages.agreement_updated", "Rebate agreement updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(agreement, message));
    }

    /// <summary>Deletes a draft agreement (soft delete). Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204 without content.</returns>
    [HttpDelete("{id:guid}", Name = "rebates.agreements.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteRebateAgreementCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>
    /// Activates a draft agreement that has what its kind needs (a tier, the target and amount of the bonus, or a contribution): the
    /// structure is locked and accruals can be calculated. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The agreement as it is now.</returns>
    [HttpPost("{id:guid}/activate", Name = "rebates.agreements.activate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RebateAgreementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Activate(Guid id, CancellationToken cancellationToken)
    {
        var agreement = await mediator.Send(new ActivateRebateAgreementCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rebates.messages.agreement_activated", "Rebate agreement activated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(agreement, message));
    }

    /// <summary>
    /// Closes an active agreement: no further accruals are calculated; open accruals can still be settled. Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="id">The agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The agreement as it is now.</returns>
    [HttpPost("{id:guid}/close", Name = "rebates.agreements.close")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RebateAgreementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Close(Guid id, CancellationToken cancellationToken)
    {
        var agreement = await mediator.Send(new CloseRebateAgreementCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rebates.messages.agreement_closed", "Rebate agreement closed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(agreement, message));
    }
}
