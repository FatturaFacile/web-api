// <copyright file="WorkflowInstancesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Api.Workflows;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Application.Workflows.Reports;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The approval runs.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(WorkflowRoutes.Instances)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WorkflowInstancesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The instances the caller sees.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet(Name = "workflows.instances.index")]
    [ModuleAccess(WorkflowRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorkflowInstanceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var result = await mediator.Send(
            new ListWorkflowInstancesQuery(
                GridRequestReader.Read(Request.Query),
                query.ReadText("status"),
                query.ReadText("approvable_type"),
                query.ReadGuid("approvable_id"),
                query.ReadGuid("workflow_definition_id")),
            cancellationToken).ConfigureAwait(false);
        return result.IsValues
            ? Ok(ApiResponse.Values(result.Values!))
            : Ok(ApiResponse.Paged(result.Page!, await MessageAsync("instancesListed", "Workflow instances retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Starts an approval.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost(Name = "workflows.instances.store")]
    [ModuleAccess(WorkflowRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WorkflowInstanceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Store(
        [FromBody] JsonElement body,
        [FromServices] IValidator<StartWorkflowInstanceCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await WorkflowInstancePayload.ReadStartAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("instanceStarted", "Workflow instance started", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>One instance with its steps.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("{id:guid}", Name = "workflows.instances.show")]
    [ModuleAccess(WorkflowRoutes.Module)]
    [ProducesResponseType<ApiResponse<WorkflowInstanceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetWorkflowInstanceQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("instanceLoaded", "Workflow instance retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>The audit chain.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("{id:guid}/audit-trail", Name = "workflows.instances.audit-trail")]
    [ModuleAccess(WorkflowRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorkflowAuditEntryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AuditTrail(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetWorkflowAuditTrailQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("auditTrailLoaded", "Audit trail retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Recomputes the audit chain.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("{id:guid}/audit-trail/verify", Name = "workflows.instances.audit-trail.verify")]
    [ModuleAccess(WorkflowRoutes.Module)]
    [ProducesResponseType<ApiResponse<WorkflowAuditVerificationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> VerifyAuditTrail(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new VerifyWorkflowAuditTrailQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("auditTrailVerified", "Audit trail verified", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>The approval evidence as a PDF.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("{id:guid}/evidence", Name = "workflows.instances.evidence")]
    [ModuleAccess(WorkflowRoutes.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Evidence(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetWorkflowEvidenceQuery(id), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Cancels a pending instance.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The optional body with the reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/cancel", Name = "workflows.instances.cancel")]
    [ModuleAccess(WorkflowRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WorkflowInstanceActionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Cancel(
        Guid id,
        [FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)] JsonElement? body,
        CancellationToken cancellationToken)
    {
        var reason = body is { } value ? new JsonFieldReader().ReadString(value, "reason").Value : null;
        var result = await mediator.Send(new CancelWorkflowInstanceCommand(id, reason), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("instanceCancelled", "Workflow instance successfully cancelled.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Takes back an own request.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/withdraw", Name = "workflows.instances.withdraw")]
    [ModuleAccess(WorkflowRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WorkflowInstanceActionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Withdraw(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new WithdrawWorkflowInstanceCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("instanceWithdrawn", "Workflow instance withdrawn", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>What happened and who has to act.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("{id:guid}/timeline", Name = "workflows.instances.timeline")]
    [ModuleAccess(WorkflowRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorkflowTimelineEntryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Timeline(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetWorkflowTimelineQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("timelineLoaded", "Timeline retrieved", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(WorkflowRoutes.Messages + key, fallback, cancellationToken);
}
