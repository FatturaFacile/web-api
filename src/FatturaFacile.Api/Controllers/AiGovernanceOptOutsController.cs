// <copyright file="AiGovernanceOptOutsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AiGovernance;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AiGovernance.Common;
using FatturaFacile.Application.AiGovernance.OptOuts;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The right to object to the AI processing (nLPD, GDPR): the registry of the data protection officer (module "ai_governance")
/// and the self service of every member (module "ai_governance_self").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/ai-governance")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AiGovernanceOptOutsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the opt-out registry, the newest first. Filter by "subject_type", "subject_id" and "active"; the grid protocol pages it.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page of objections.</returns>
    [HttpGet("opt-outs", Name = "ai-governance.opt-outs.index")]
    [ModuleAccess(AiGovernanceModule.Name)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<OptOutDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListOptOutsQuery(GridRequestReader.Read(Request.Query), AiGovernanceQueries.OptOuts(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("ai_governance.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Registers the objection of a user, customer, supplier or employee, effective immediately. It is idempotent: an objection in
    /// force is returned as it is. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The objection.</returns>
    [HttpPost("opt-outs", Name = "ai-governance.opt-outs.store")]
    [ModuleAccess(AiGovernanceModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OptOutDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateOptOutCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AiGovernancePayload.CreateOptOutAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var optOut = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_governance.messages.opt_out_saved", "The objection was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(optOut, message));
    }

    /// <summary>Tells whether a subject objected to the AI processing; any member may ask ("subject_type", "subject_id").</summary>
    /// <param name="subjectType">The kind of the subject.</param>
    /// <param name="subjectId">The subject.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether an objection is in force, and the objection.</returns>
    [HttpGet("opt-outs/status", Name = "ai-governance.opt-outs.status")]
    [ModuleAccess(AiGovernanceModule.SelfService)]
    [ProducesResponseType<ApiResponse<OptOutStatusDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Status([FromQuery(Name = "subject_type")] string? subjectType, [FromQuery(Name = "subject_id")] string? subjectId, CancellationToken cancellationToken)
    {
        var status = await mediator.Send(new GetOptOutStatusQuery(subjectType, subjectId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_governance.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(status, message));
    }

    /// <summary>Revokes an objection; the row stays as the evidence of the objection and of its withdrawal.</summary>
    /// <param name="id">The objection.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The revoked objection.</returns>
    [HttpDelete("opt-outs/{id:guid}", Name = "ai-governance.opt-outs.destroy")]
    [ModuleAccess(AiGovernanceModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OptOutDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        var optOut = await mediator.Send(new RevokeOptOutCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_governance.messages.opt_out_revoked", "The objection was revoked.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(optOut, message));
    }

    /// <summary>Tells whether the signed-in user objected to the AI processing of the own requests.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether an objection is in force, and the objection.</returns>
    [HttpGet("me/opt-out", Name = "ai-governance.me.opt-out.show")]
    [ModuleAccess(AiGovernanceModule.SelfService)]
    [ProducesResponseType<ApiResponse<OptOutStatusDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ShowSelf(CancellationToken cancellationToken)
    {
        var status = await mediator.Send(new GetSelfOptOutQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_governance.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(status, message));
    }

    /// <summary>
    /// The signed-in user objects to ("opted_out": true, with an optional "reason"), or accepts again ("opted_out": false), the AI
    /// processing of the own requests. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether an objection is in force, and the objection.</returns>
    [HttpPut("me/opt-out", Name = "ai-governance.me.opt-out.update")]
    [ModuleAccess(AiGovernanceModule.SelfService, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OptOutStatusDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateSelf([FromBody] JsonElement body, [FromServices] IValidator<UpdateSelfOptOutCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AiGovernancePayload.UpdateSelfOptOutAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var status = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = status.OptedOut
            ? await messages.TranslateAsync("ai_governance.messages.opt_out_saved", "The objection was saved.", cancellationToken).ConfigureAwait(false)
            : await messages.TranslateAsync("ai_governance.messages.opt_out_revoked", "The objection was revoked.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(status, message));
    }
}
