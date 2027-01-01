// <copyright file="BuyingLegacyRequisitionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Buying;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Buying;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The legacy requisition routes (Laravel "RequisitionController" on "procurement/requisitions", module "procurement"): the
/// same requisitions as <see cref="BuyingRequisitionsController"/> with the older field names (quantity_requested,
/// uom, required_by_date) and the draft/pending_approval/approved/rejected/cancelled life cycle.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/procurement/requisitions")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BuyingLegacyRequisitionsController(ISender mediator, Operations.ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the requisitions (grid protocol).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "procurement.requisitions.index")]
    [ModuleAccess(PurchaseOrdersController.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(RequisitionHttp.ReadList(Request.Query, pendingForCaller: false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("buying.messages.requisitions_listed", "Purchase requisitions retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(RequisitionHttp.Envelope(result, message));
    }

    /// <summary>
    /// Creates a draft requisition. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The requisition fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created requisition.</returns>
    [HttpPost("", Name = "procurement.requisitions.store")]
    [ModuleAccess(PurchaseOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RequisitionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveRequisitionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RequisitionPayload.Parse(body, legacy: true).EnsureTypesAsync(id: null, validator, cancellationToken).ConfigureAwait(false);
        var requisition = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("buying.messages.requisition_created", "Purchase requisition created", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("procurement.requisitions.show", new { id = requisition.Id, version = "1" }, ApiResponse.Success(requisition, message));
    }

    /// <summary>
    /// Gets a requisition.
    /// </summary>
    /// <param name="id">The requisition identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requisition.</returns>
    [HttpGet("{id:guid}", Name = "procurement.requisitions.show")]
    [ModuleAccess(PurchaseOrdersController.Module)]
    [ProducesResponseType<ApiResponse<RequisitionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var requisition = await mediator.Send(new GetRequisitionQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("buying.messages.requisition_retrieved", "Purchase requisition retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(requisition, message));
    }

    /// <summary>
    /// Updates a draft requisition.
    /// </summary>
    /// <param name="id">The requisition identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requisition.</returns>
    [HttpPut("{id:guid}", Name = "procurement.requisitions.update")]
    [HttpPatch("{id:guid}")]
    [ModuleAccess(PurchaseOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RequisitionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveRequisitionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RequisitionPayload.Parse(body, legacy: true).EnsureTypesAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var requisition = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("buying.messages.requisition_updated", "Purchase requisition updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(requisition, message));
    }

    /// <summary>
    /// Deletes a draft requisition.
    /// </summary>
    /// <param name="id">The requisition identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{id:guid}", Name = "procurement.requisitions.destroy")]
    [ModuleAccess(PurchaseOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteRequisitionCommand(id, Legacy: true), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("buying.messages.requisition_deleted", "Purchase requisition deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Submits a requisition for approval and locks it.
    /// </summary>
    /// <param name="id">The requisition identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requisition.</returns>
    [HttpPost("{id:guid}/submit-approval", Name = "procurement.requisitions.submit-approval")]
    [ModuleAccess(PurchaseOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RequisitionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SubmitApproval(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SubmitRequisitionCommand(id, Channel: null, AcknowledgeBudgetWarning: true, RequisitionHttp.Address(HttpContext), RequisitionHttp.Agent(HttpContext), Legacy: true), cancellationToken).ConfigureAwait(false);
        var requisition = await OrderWhenApprovedAsync(result.Requisition, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("buying.messages.requisition_submitted", "Purchase requisition submitted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(requisition, message));
    }

    /// <summary>
    /// Approves the current tier of a requisition.
    /// </summary>
    /// <param name="id">The requisition identifier.</param>
    /// <param name="body">The optional "comment".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requisition.</returns>
    [HttpPost("{id:guid}/approve", Name = "procurement.requisitions.approve")]
    [ModuleAccess(PurchaseOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RequisitionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Approve(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, CancellationToken cancellationToken) =>
        DecideAsync(id, approve: true, body, "buying.messages.requisition_approved", "Purchase requisition approved", cancellationToken);

    /// <summary>
    /// Rejects the current tier of a requisition.
    /// </summary>
    /// <param name="id">The requisition identifier.</param>
    /// <param name="body">The optional "comment".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requisition.</returns>
    [HttpPost("{id:guid}/reject", Name = "procurement.requisitions.reject")]
    [ModuleAccess(PurchaseOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RequisitionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Reject(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, CancellationToken cancellationToken) =>
        DecideAsync(id, approve: false, body, "buying.messages.requisition_rejected", "Purchase requisition rejected", cancellationToken);

    /// <summary>
    /// Cancels a requisition (its requester or an administrator, before conversion).
    /// </summary>
    /// <param name="id">The requisition identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requisition.</returns>
    [HttpPost("{id:guid}/cancel", Name = "procurement.requisitions.cancel")]
    [ModuleAccess(PurchaseOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RequisitionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var requisition = await mediator.Send(new CancelRequisitionCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("buying.messages.requisition_cancelled", "Purchase requisition cancelled", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(requisition, message));
    }

    private async Task<IActionResult> DecideAsync(Guid id, bool approve, JsonElement? body, string key, string fallback, CancellationToken cancellationToken)
    {
        var command = new DecideRequisitionCommand(id, approve, RequisitionHttp.ReadString(body, "comment"), Channel: null, RequisitionHttp.Address(HttpContext), RequisitionHttp.Agent(HttpContext), Legacy: true);
        var decided = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var requisition = await OrderWhenApprovedAsync(decided, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(requisition, message));
    }

    /// <summary>
    /// Laravel turns an approval of these routes into draft purchase orders once the approval is saved.
    /// </summary>
    /// <param name="requisition">The requisition after the submission or decision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ordered requisition, or the given one when it was not turned into orders.</returns>
    private async Task<RequisitionDto> OrderWhenApprovedAsync(RequisitionDto requisition, CancellationToken cancellationToken) =>
        StatusMatch.Is(requisition.Status, RequisitionStatuses.Approved)
            ? await mediator.Send(new OrderApprovedRequisitionCommand(requisition.Id), cancellationToken).ConfigureAwait(false) ?? requisition
            : requisition;
}
