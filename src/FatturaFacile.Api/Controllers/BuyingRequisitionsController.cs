// <copyright file="BuyingRequisitionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Buying;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Purchase requisitions of the active tenant, v1 vocabulary (Laravel "PurchaseRequisitionController", module "procurement"):
/// CRUD of the drafts, budget preview, submission, approval and rejection and the conversion into an RFQ or a purchase order
/// (the one-click email action is in <see cref="BuyingRequisitionOneClickController"/>).
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/procurement/purchase-requisitions")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BuyingRequisitionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the requisitions (status, urgency, cost center, project, requester, date and search filters, grid protocol).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "procurement.purchase-requisitions.index")]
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
    [HttpPost("", Name = "procurement.purchase-requisitions.store")]
    [ModuleAccess(PurchaseOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RequisitionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveRequisitionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RequisitionPayload.Parse(body, legacy: false).EnsureTypesAsync(id: null, validator, cancellationToken).ConfigureAwait(false);
        var requisition = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("buying.messages.requisition_created", "Purchase requisition created", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("procurement.purchase-requisitions.show", new { id = requisition.Id, version = "1" }, ApiResponse.Success(requisition, message));
    }

    /// <summary>
    /// Previews the budget impact of lines without saving anything.
    /// </summary>
    /// <param name="body">The cost center, currency, fiscal year and lines.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The budget check.</returns>
    [HttpPost("budget-preview", Name = "procurement.purchase-requisitions.budget-preview")]
    [ModuleAccess(PurchaseOrdersController.Module)]
    [ProducesResponseType<ApiResponse<RequisitionBudgetCheck>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> BudgetPreview([FromBody] JsonElement body, [FromServices] IValidator<BudgetPreviewQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new BudgetPreviewQuery
        {
            CostCenterId = reader.ReadGuid(body, "cost_center_id"),
            Currency = reader.ReadString(body, "currency"),
            FiscalYear = reader.ReadInt(body, "fiscal_year"),
            ExcludeRequisitionId = reader.ReadGuid(body, "exclude_requisition_id"),
            Lines = RequisitionPayload.ReadLines(reader, body, legacy: false),
        };
        var check = await mediator.Send(await reader.EnsureTypesAsync(query, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("buying.messages.budget_previewed", "Budget preview computed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(check, message));
    }

    /// <summary>
    /// Lists the requisitions awaiting the caller's approval (module "workflow" in Laravel).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("pending-approvals", Name = "procurement.purchase-requisitions.pending-approvals")]
    [ModuleAccess(PurchaseOrdersController.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> PendingApprovals(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(RequisitionHttp.ReadList(Request.Query, pendingForCaller: true), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("buying.messages.requisitions_listed", "Purchase requisitions retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(RequisitionHttp.Envelope(result, message));
    }

    /// <summary>
    /// Gets a requisition with its lines, history, document links and approval steps.
    /// </summary>
    /// <param name="id">The requisition identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requisition.</returns>
    [HttpGet("{id:guid}", Name = "procurement.purchase-requisitions.show")]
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
    /// Updates a draft or returned requisition (the lines are replaced when sent).
    /// </summary>
    /// <param name="id">The requisition identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requisition.</returns>
    [HttpPut("{id:guid}", Name = "procurement.purchase-requisitions.update")]
    [HttpPatch("{id:guid}")]
    [ModuleAccess(PurchaseOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RequisitionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveRequisitionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RequisitionPayload.Parse(body, legacy: false).EnsureTypesAsync(id, validator, cancellationToken).ConfigureAwait(false);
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
    [HttpDelete("{id:guid}", Name = "procurement.purchase-requisitions.destroy")]
    [ModuleAccess(PurchaseOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteRequisitionCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("buying.messages.requisition_deleted", "Purchase requisition deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Submits a requisition for approval; a hard budget block answers 422 with the blocked requisition.
    /// </summary>
    /// <param name="id">The requisition identifier.</param>
    /// <param name="body">The optional "channel" and "acknowledge_budget_warning".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requisition.</returns>
    [HttpPost("{id:guid}/submit", Name = "procurement.purchase-requisitions.submit")]
    [ModuleAccess(PurchaseOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RequisitionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Submit(Guid id, [FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)] JsonElement? body, CancellationToken cancellationToken)
    {
        var command = new SubmitRequisitionCommand(id, RequisitionHttp.ReadString(body, "channel"), RequisitionHttp.Flag(body, "acknowledge_budget_warning"), RequisitionHttp.Address(HttpContext), RequisitionHttp.Agent(HttpContext));
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        if (result.BudgetBlocked)
        {
            var blocked = await messages.TranslateAsync("buying.messages.budget_blocked", "The budget does not allow this requisition", cancellationToken).ConfigureAwait(false);
            return UnprocessableEntity(ApiResponse.Success(result.Requisition, blocked));
        }

        var message = await messages.TranslateAsync("buying.messages.requisition_submitted", "Purchase requisition submitted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result.Requisition, message));
    }

    /// <summary>
    /// Approves the current tier of a requisition.
    /// </summary>
    /// <param name="id">The requisition identifier.</param>
    /// <param name="body">The optional "comment" and "channel".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requisition.</returns>
    [HttpPost("{id:guid}/approve", Name = "procurement.purchase-requisitions.approve")]
    [ModuleAccess(PurchaseOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RequisitionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Approve(Guid id, [FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)] JsonElement? body, CancellationToken cancellationToken) =>
        DecideAsync(id, approve: true, body, "buying.messages.requisition_approved", "Purchase requisition approved", cancellationToken);

    /// <summary>
    /// Rejects the current tier of a requisition (a comment of at least 3 characters is required).
    /// </summary>
    /// <param name="id">The requisition identifier.</param>
    /// <param name="body">The "comment" and optional "channel".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requisition.</returns>
    [HttpPost("{id:guid}/reject", Name = "procurement.purchase-requisitions.reject")]
    [ModuleAccess(PurchaseOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RequisitionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Reject(Guid id, [FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)] JsonElement? body, CancellationToken cancellationToken) =>
        DecideAsync(id, approve: false, body, "buying.messages.requisition_rejected", "Purchase requisition rejected", cancellationToken);

    /// <summary>
    /// Converts quantities of approved requisition lines into one draft RFQ ("target_type" rfq) or purchase order ("po").
    /// </summary>
    /// <param name="body">The "target_type", the supplier or suppliers, the optional document fields and the "items".</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document created, the links and the requisitions touched.</returns>
    [HttpPost("convert", Name = "procurement.purchase-requisitions.convert")]
    [ModuleAccess(PurchaseOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConversionResult>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Convert([FromBody] JsonElement body, [FromServices] IValidator<ConvertRequisitionsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RequisitionConvertPayload.ParseAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("buying.messages.requisition_converted", "Purchase requisition converted", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> DecideAsync(Guid id, bool approve, JsonElement? body, string key, string fallback, CancellationToken cancellationToken)
    {
        var command = new DecideRequisitionCommand(id, approve, RequisitionHttp.ReadString(body, "comment"), RequisitionHttp.ReadString(body, "channel"), RequisitionHttp.Address(HttpContext), RequisitionHttp.Agent(HttpContext));
        var requisition = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(requisition, message));
    }
}
