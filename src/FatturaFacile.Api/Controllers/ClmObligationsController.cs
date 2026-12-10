// <copyright file="ClmObligationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Clm;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Clm.Obligations;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The obligations of the CLM contracts, module "contracts" (Laravel "ClmObligationController"): the compliance dashboard,
/// the creation, the change, the completion (a recurring obligation spawns its next occurrence) and the waiver.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/clm")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ClmObligationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = ClmClauseTemplatesController.Module;

    /// <summary>
    /// The obligation compliance dashboard: the counters and a list ordered by due day. The legacy filters "contract_id",
    /// "owner_user_id", "status", "obligation_type" and "due_within_days" narrow the list; the first two narrow the counters too.
    /// </summary>
    /// <param name="contractId">The contract to keep.</param>
    /// <param name="ownerUserId">The owner to keep.</param>
    /// <param name="status">The state to keep.</param>
    /// <param name="obligationType">The kind to keep.</param>
    /// <param name="dueWithinDays">Keeps the pending and in-progress obligations due within this number of days.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The counters and a page of obligations, or the distinct values of a column.</returns>
    [HttpGet("obligations/compliance", Name = "clm.obligations.compliance")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ClmObligationComplianceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Compliance(
        [FromQuery(Name = "contract_id")] string? contractId,
        [FromQuery(Name = "owner_user_id")] string? ownerUserId,
        [FromQuery(Name = "status")] string? status,
        [FromQuery(Name = "obligation_type")] string? obligationType,
        [FromQuery(Name = "due_within_days")] string? dueWithinDays,
        CancellationToken cancellationToken)
    {
        var filter = new ClmObligationFilter(ClmQuery.Id(contractId), ClmQuery.Id(ownerUserId), status, obligationType, ClmQuery.Number(dueWithinDays));
        var result = await mediator.Send(new GetClmObligationComplianceQuery(GridRequestReader.Read(Request.Query), filter), cancellationToken).ConfigureAwait(false);
        if (result.Rows.IsValues)
        {
            return Ok(ApiResponse.Values(result.Rows.Values!));
        }

        var page = result.Rows.Page!;
        var message = await messages.TranslateAsync("clm.messages.obligation_compliance", "Obligation compliance", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(new ClmObligationComplianceDto(result.Summary, page.Items), message, page.ToMeta()));
    }

    /// <summary>
    /// Adds an obligation to a contract; it starts pending and its owner defaults to the caller. Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="id">The contract.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the obligation.</returns>
    [HttpPost("contracts/{id:guid}/obligations", Name = "clm.obligations.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ClmObligationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreateClmObligationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ClmPayload.CreateObligationAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var obligation = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("clm.messages.obligation_created", "Obligation created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(obligation, message));
    }

    /// <summary>
    /// Changes the fields of an obligation that are sent and filled; a field sent empty keeps its value. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="obligationId">The obligation.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved obligation.</returns>
    [HttpPut("obligations/{obligationId:guid}", Name = "clm.obligations.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ClmObligationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid obligationId, [FromBody] JsonElement body, [FromServices] IValidator<UpdateClmObligationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ClmPayload.UpdateObligationAsync(obligationId, body, validator, cancellationToken).ConfigureAwait(false);
        var obligation = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("clm.messages.obligation_updated", "Obligation updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(obligation, message));
    }

    /// <summary>
    /// Completes an obligation; when it has a recurrence rule, the next occurrence is created pending. A closed obligation
    /// answers 422. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="obligationId">The obligation.</param>
    /// <param name="body">The evidence document and the closing notes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The completed obligation.</returns>
    [HttpPost("obligations/{obligationId:guid}/complete", Name = "clm.obligations.complete")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ClmObligationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Complete(Guid obligationId, [FromBody] CompleteClmObligationCommand body, CancellationToken cancellationToken)
    {
        var obligation = await mediator.Send(ClmCommandBinding.With(body, obligationId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("clm.messages.obligation_completed", "Obligation completed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(obligation, message));
    }

    /// <summary>
    /// Waives an obligation: it is closed without being fulfilled. A closed obligation answers 422. Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="obligationId">The obligation.</param>
    /// <param name="body">The closing notes; an evidence document is accepted and ignored, like in the legacy code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The waived obligation.</returns>
    [HttpPost("obligations/{obligationId:guid}/waive", Name = "clm.obligations.waive")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ClmObligationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Waive(Guid obligationId, [FromBody] WaiveClmObligationCommand body, CancellationToken cancellationToken)
    {
        var obligation = await mediator.Send(ClmCommandBinding.With(body, obligationId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("clm.messages.obligation_waived", "Obligation waived", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(obligation, message));
    }
}
