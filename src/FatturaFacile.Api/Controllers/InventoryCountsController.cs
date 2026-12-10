// <copyright file="InventoryCountsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Adjustments;
using FatturaFacile.Application.Inventory.Counts;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The physical count sessions of the active tenant (Laravel "InventoryCountController" and "CountWorkflowController", module
/// "inventory"): opening a count of a warehouse, zone or bins, and listing the counts.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/counts")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryCountsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = InventoryLabelsController.Module;

    private static readonly string[] PendingFlags = ["1", "true", "on", "yes"];

    /// <summary>
    /// Lists the count sessions, newest first, with the grid protocol.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sessions, without their lines.</returns>
    [HttpGet("", Name = "inventory.counts.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InventoryCountSessionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var (warehouse, requested) = InventoryQuery.Uuid(Request.Query, "warehouse_id");
        var query = new ListInventoryCountsQuery(GridRequestReader.Read(Request.Query), warehouse, requested, InventoryQuery.Text(Request.Query, "status"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("inventory.counts.listed", "Inventory counts retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Opens a physical count of a warehouse (optionally of one zone or some bins) with one line per stock quant it covers. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The warehouse, the kind of count, the day and the optional scope.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The session with its lines.</returns>
    [HttpPost("", Name = "inventory.counts.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InventoryCountSessionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateInventoryCountCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(CountPayload.Create(body, reader), validator, cancellationToken).ConfigureAwait(false);
        var session = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.counts.created", "Inventory count created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(session, message));
    }

    /// <summary>
    /// Lists the counts being counted (at most 200, by scheduled day); with "assigned_to=me" only the ones assigned to the current
    /// user.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sessions, without their lines.</returns>
    [HttpGet("assigned", Name = "inventory.counts.assigned")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InventoryCountSessionDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Assigned(CancellationToken cancellationToken)
    {
        var onlyMine = string.Equals(InventoryQuery.Text(Request.Query, "assigned_to"), "me", StringComparison.Ordinal);
        var sessions = await mediator.Send(new ListAssignedInventoryCountsQuery(onlyMine), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.counts.assigned", "Assigned inventory counts retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(sessions, message));
    }

    /// <summary>
    /// Shows a count with its warehouse and counting lines; a blind count never carries the system quantity, the unit cost or the variance.
    /// </summary>
    /// <param name="id">The session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The session with its lines.</returns>
    [HttpGet("{id:guid}", Name = "inventory.counts.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<InventoryCountSessionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var session = await mediator.Send(new GetInventoryCountQuery(id), cancellationToken).ConfigureAwait(false);
        return await RespondAsync(session, "inventory.counts.retrieved", "Inventory count retrieved successfully", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Approves one level of the differences of a count: level 1 is the warehouse manager (owner or admin), level 2 the finance approver
    /// (owner or accountant) and waits for level 1. Whoever submitted the differences cannot approve and each level needs a different
    /// person; the last approval posts the stock movements. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The session.</param>
    /// <param name="level">The approval level (1 or 2).</param>
    /// <param name="body">The optional notes.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated count.</returns>
    [HttpPost("{id:guid}/approvals/{level:int}/approve", Name = "inventory.counts.approvals.approve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InventoryCountSessionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ApproveLevel(Guid id, int level, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ApproveInventoryCountLevelCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(CountWorkflowPayload.Approve(body ?? default, reader, id, level), validator, cancellationToken).ConfigureAwait(false);
        var session = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(session, "inventory.counts.level_approved", "Inventory count level approved successfully", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Rejects one level of the differences of a count (same approvers as the approval); the reason is mandatory. Nothing is posted and
    /// the count goes back in progress. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The session.</param>
    /// <param name="level">The approval level (1 or 2).</param>
    /// <param name="body">The reason and notes.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated count.</returns>
    [HttpPost("{id:guid}/approvals/{level:int}/reject", Name = "inventory.counts.approvals.reject")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InventoryCountSessionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RejectLevel(Guid id, int level, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<RejectInventoryCountLevelCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(CountWorkflowPayload.Reject(body ?? default, reader, id, level), validator, cancellationToken).ConfigureAwait(false);
        var session = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(session, "inventory.counts.level_rejected", "Inventory count level rejected successfully", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Assigns a count to a counter (owner or admin); a null "assigned_to" clears the assignment. Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="id">The session.</param>
    /// <param name="body">The assignee.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated count.</returns>
    [HttpPost("{id:guid}/assign", Name = "inventory.counts.assign")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InventoryCountSessionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Assign(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<AssignInventoryCountCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(CountWorkflowPayload.Assign(body ?? default, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var session = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(session, "inventory.counts.assignment_updated", "Inventory count assignment updated successfully", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Cancels a count in progress (owner or admin): nothing is posted and its stock freeze ends. Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="id">The session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated count.</returns>
    [HttpPost("{id:guid}/cancel", Name = "inventory.counts.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InventoryCountSessionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var session = await mediator.Send(new CancelInventoryCountCommand(id), cancellationToken).ConfigureAwait(false);
        return await RespondAsync(session, "inventory.counts.cancelled", "Inventory count cancelled successfully", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the audit trail of a count (owner, admin or finance approver): freeze and unfreeze, assignment, recounts, submission, approvals
    /// and rejections with user and time.
    /// </summary>
    /// <param name="id">The session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The events, oldest first.</returns>
    [HttpGet("{id:guid}/events", Name = "inventory.counts.events")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InventoryCountEventDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Events(Guid id, CancellationToken cancellationToken)
    {
        var events = await mediator.Send(new ListInventoryCountEventsQuery(id), cancellationToken).ConfigureAwait(false);
        return await RespondAsync(events, "inventory.counts.events_listed", "Inventory count events retrieved successfully", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Freezes the stock of an open count (owner or admin): no movement may touch the counted area until the differences are approved or
    /// the count is cancelled. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The session.</param>
    /// <param name="body">The optional reason and notes.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated count.</returns>
    [HttpPost("{id:guid}/freeze", Name = "inventory.counts.freeze")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InventoryCountSessionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Freeze(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<FreezeInventoryCountCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(CountWorkflowPayload.Freeze(body ?? default, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var session = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(session, "inventory.counts.frozen", "Inventory count stock frozen successfully", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Submits the differences of a count (owner or admin): every counted line that differs from its system quantity becomes an
    /// adjustment line valued at the snapshot cost. Within the approval limits the adjustment is posted at once and the count is
    /// reconciled; above them the count waits for approval. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The adjustment that carries the differences.</returns>
    [HttpPost("{id:guid}/reconcile", Name = "inventory.counts.reconcile")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InventoryAdjustmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reconcile(Guid id, CancellationToken cancellationToken)
    {
        var adjustment = await mediator.Send(new ReconcileInventoryCountCommand(id), cancellationToken).ConfigureAwait(false);
        return await RespondAsync(adjustment, "inventory.counts.reconciled", "Inventory count differences submitted successfully", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Records the quantity a counter found on one line. The answer is blind-safe. Send an "Idempotency-Key" header to make retries safe;
    /// a known "client_entry_id" also makes a resend change nothing.
    /// </summary>
    /// <param name="id">The session.</param>
    /// <param name="body">The line, the quantity found and the optional client entry id, device and notes.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether the line goes back for a recount.</returns>
    [HttpPost("{id:guid}/record-count", Name = "inventory.counts.record-count")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InventoryCountRecordedDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RecordCount(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RecordInventoryCountCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(CountWorkflowPayload.Record(body, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var recorded = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(recorded, "inventory.counts.count_recorded", "Count recorded successfully", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Records several counts at once (the offline sync of a device): each entry has a client entry id, so a resend changes nothing, and
    /// an entry that breaks a rule is reported as rejected without stopping the others. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The session.</param>
    /// <param name="body">The entries and the optional device.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome of every entry.</returns>
    [HttpPost("{id:guid}/record-counts", Name = "inventory.counts.record-counts")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InventoryCountBatchResultDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RecordCounts(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RecordInventoryCountBatchCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(CountWorkflowPayload.Batch(body, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var results = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(results, "inventory.counts.counts_recorded", "Counts recorded successfully", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Sends counted lines back for a recount: the first count is kept and the lines are counted again from scratch. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The session.</param>
    /// <param name="body">The lines to count again.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of lines sent back.</returns>
    [HttpPost("{id:guid}/recount", Name = "inventory.counts.recount")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InventoryCountRecountDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Recount(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RecountInventoryCountCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(CountWorkflowPayload.Recount(body, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var recount = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(recount, "inventory.counts.recount_requested", "Inventory count lines sent back for a recount successfully", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Shows the count sheet of a count: the lines to count, blind while the count is blind. With "pending=1" only the lines still to
    /// count (including recounts).
    /// </summary>
    /// <param name="id">The session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The session and the lines.</returns>
    [HttpGet("{id:guid}/sheet", Name = "inventory.counts.sheet")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<InventoryCountSheetDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Sheet(Guid id, CancellationToken cancellationToken)
    {
        var pending = InventoryQuery.Text(Request.Query, "pending") is { } raw && PendingFlags.Contains(raw, StringComparer.OrdinalIgnoreCase);
        var sheet = await mediator.Send(new GetInventoryCountSheetQuery(id, pending), cancellationToken).ConfigureAwait(false);
        return await RespondAsync(sheet, "inventory.counts.sheet_retrieved", "Inventory count sheet retrieved successfully", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Releases the stock freeze of an open count (owner or admin): an administrative override whose reason is mandatory and kept in the
    /// audit trail of the count. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The session.</param>
    /// <param name="body">The reason and notes.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated count.</returns>
    [HttpPost("{id:guid}/unfreeze", Name = "inventory.counts.unfreeze")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InventoryCountSessionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Unfreeze(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<UnfreezeInventoryCountCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(CountWorkflowPayload.Unfreeze(body ?? default, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var session = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(session, "inventory.counts.unfrozen", "Inventory count stock released successfully", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Shows the reconciliation of a count (owner, admin or finance approver): system, counted and final quantity, the variance per line,
    /// the totals, the approval level the variances call for, the approval trail and the link to the adjustment.
    /// </summary>
    /// <param name="id">The session.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reconciliation.</returns>
    [HttpGet("{id:guid}/variance", Name = "inventory.counts.variance")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<InventoryCountVarianceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Variance(Guid id, CancellationToken cancellationToken)
    {
        var variance = await mediator.Send(new GetInventoryCountVarianceQuery(id), cancellationToken).ConfigureAwait(false);
        return await RespondAsync(variance, "inventory.counts.variance_retrieved", "Inventory count variance retrieved successfully", cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> RespondAsync<T>(T data, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }
}
