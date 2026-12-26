// <copyright file="WorkflowInboxController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The inbox of the signed-in member and the decisions.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(WorkflowRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WorkflowInboxController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Records a decision.</summary>
    /// <param name="stepId">The step id.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("steps/{stepId:guid}/decide", Name = "workflows.decisions.decide")]
    [ModuleAccess(WorkflowRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WorkflowInstanceStepDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Decide(
        Guid stepId,
        [FromBody] JsonElement body,
        [FromServices] IValidator<DecideWorkflowStepCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await WorkflowInstancePayload.ReadDecisionAsync(stepId, body, Request, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("decisionRecorded", "Decision recorded", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>The open approvals, with filters and counters.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("my-tasks", Name = "workflows.inbox.my-tasks")]
    [ModuleAccess(WorkflowRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorkflowTaskDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> MyTasks(CancellationToken cancellationToken) => TasksAsync(filtered: true, cancellationToken);

    /// <summary>The open approvals.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("my-pending", Name = "workflows.decisions.my-pending")]
    [ModuleAccess(WorkflowRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorkflowTaskDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public Task<IActionResult> MyPending(CancellationToken cancellationToken) => TasksAsync(filtered: false, cancellationToken);

    /// <summary>The decisions the caller took.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("my-history", Name = "workflows.inbox.my-history")]
    [ModuleAccess(WorkflowRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorkflowHistoryEntryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> MyHistory(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var result = await mediator.Send(
            new ListMyHistoryQuery(
                GridRequestReader.Read(Request.Query),
                query.ReadText("decision"),
                query.ReadText("from"),
                query.ReadText("to"),
                query.ReadText("per_page")),
            cancellationToken).ConfigureAwait(false);
        return await GridAsync(result, "historyListed", "Approval history retrieved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>The approvals the caller asked for.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("my-requests", Name = "workflows.inbox.my-requests")]
    [ModuleAccess(WorkflowRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorkflowInstanceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> MyRequests(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var result = await mediator.Send(
            new ListMyRequestsQuery(GridRequestReader.Read(Request.Query), query.ReadText("status"), query.ReadText("per_page")),
            cancellationToken).ConfigureAwait(false);
        return await GridAsync(result, "requestsListed", "Approval requests retrieved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>The counters of the header badge.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("pending-count", Name = "workflows.inbox.pending-count")]
    [ModuleAccess(WorkflowRoutes.Module)]
    [ProducesResponseType<ApiResponse<WorkflowPendingCountDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> PendingCount(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetWorkflowPendingCountQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("pendingCounted", "Pending approvals counted", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>The document types that can go through approval.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("subject-types", Name = "workflows.subject-types")]
    [ModuleAccess(WorkflowRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorkflowSubjectTypeDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> SubjectTypes(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListWorkflowSubjectTypesQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("subjectTypesListed", "Subject types retrieved", cancellationToken).ConfigureAwait(false)));
    }

    private async Task<IActionResult> TasksAsync(bool filtered, CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var page = await mediator.Send(
            new ListMyTasksQuery(
                GridRequestReader.Read(Request.Query),
                filtered ? query.ReadText("state") : null,
                filtered ? query.ReadText("definition_code") : null,
                filtered ? query.ReadText("approvable_type") : null,
                query.ReadText("per_page")),
            cancellationToken).ConfigureAwait(false);
        if (page.Result.IsValues)
        {
            return Ok(ApiResponse.Values(page.Result.Values!));
        }

        var response = ApiResponse.Paged(
            page.Result.Page!,
            await MessageAsync("tasksListed", "Pending approvals retrieved", cancellationToken).ConfigureAwait(false));
        var meta = new Dictionary<string, object?>(response.Meta!, StringComparer.Ordinal)
        {
            ["summary"] = new Dictionary<string, int>(StringComparer.Ordinal)
            {
                ["pending_count"] = page.PendingCount,
                ["sla_breached_count"] = page.SlaBreachedCount,
                ["escalated_count"] = page.EscalatedCount,
            },
        };
        return Ok(response with { Meta = meta });
    }

    private async Task<IActionResult> GridAsync<T>(GridResult<T> result, string key, string fallback, CancellationToken cancellationToken) =>
        result.IsValues
            ? Ok(ApiResponse.Values(result.Values!))
            : Ok(ApiResponse.Paged(result.Page!, await MessageAsync(key, fallback, cancellationToken).ConfigureAwait(false)));

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(WorkflowRoutes.Messages + key, fallback, cancellationToken);
}
