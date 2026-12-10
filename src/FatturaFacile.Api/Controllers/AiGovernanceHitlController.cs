// <copyright file="AiGovernanceHitlController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AiGovernance;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AiGovernance.AuditLogs;
using FatturaFacile.Application.AiGovernance.Common;
using FatturaFacile.Application.AiGovernance.Hitl;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The human in the loop review of the AI results that would change accounting, tax or HR data (module "ai_governance", write).
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/ai-governance/hitl")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AiGovernanceHitlController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Approves a pending AI result. A decision is taken once. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="auditLogId">The record of the register.</param>
    /// <param name="body">The body: the optional "notes".</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The decided record.</returns>
    [HttpPost("{auditLogId:guid}/approve", Name = "ai-governance.hitl.approve")]
    [ModuleAccess(AiGovernanceModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AuditLogDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve(Guid auditLogId, [FromBody] JsonElement body, [FromServices] IValidator<ApproveHitlCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AiGovernancePayload.ApproveAsync(auditLogId, body, validator, cancellationToken).ConfigureAwait(false);
        var log = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_governance.messages.hitl_approved", "The AI result was approved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(log, message));
    }

    /// <summary>Rejects a pending AI result; the notes are required. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="auditLogId">The record of the register.</param>
    /// <param name="body">The body: the "notes" that explain the rejection.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The decided record.</returns>
    [HttpPost("{auditLogId:guid}/reject", Name = "ai-governance.hitl.reject")]
    [ModuleAccess(AiGovernanceModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AuditLogDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(Guid auditLogId, [FromBody] JsonElement body, [FromServices] IValidator<RejectHitlCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AiGovernancePayload.RejectAsync(auditLogId, body, validator, cancellationToken).ConfigureAwait(false);
        var log = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_governance.messages.hitl_rejected", "The AI result was rejected.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(log, message));
    }
}
