// <copyright file="InventoryOptimizationTransfersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.InventoryOptimization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.InventoryOptimization;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The inter-branch transfer suggestions and the purchase requisition drafts, module "inventory".
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory-optimization")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryOptimizationTransfersController(ISender mediator, ResourceMessages messages) : InventoryOptimizationControllerBase(messages)
{
    /// <summary>The transfer suggestions.</summary>
    /// <param name="warehouseId">Warehouse filter.</param>
    /// <param name="status">Status filter.</param>
    /// <param name="search">Search by SKU or name.</param>
    /// <param name="page">The page, from 1.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("transfers", Name = "inventory-optimization.transfers.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Transfers(
        [FromQuery(Name = "warehouse_id")] Guid? warehouseId,
        [FromQuery] string? status,
        [FromQuery] string? search,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListTransferSuggestionsQuery(warehouseId, status, search, page, perPage), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result));
    }

    /// <summary>Approves several suggestions.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("transfers/bulk-approve", Name = "inventory-optimization.transfers.bulk-approve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> BulkApprove([FromBody] TransferIdsBody body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return BulkApproveCoreAsync(body, cancellationToken);
    }

    /// <summary>Approves a suggestion and creates the transfer order.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("transfers/{id:guid}/approve", Name = "inventory-optimization.transfers.approve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ApproveTransferSuggestionCommand(id), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "transfer_approved", "Transfer approved.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Rejects a suggestion.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("transfers/{id:guid}/reject", Name = "inventory-optimization.transfers.reject")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Reject(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] RejectionBody? body,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RejectTransferSuggestionCommand(id, body?.Reason), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "transfer_rejected", "Transfer rejected.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>The purchase quantities already turned into requisition drafts.</summary>
    /// <param name="page">The page, from 1.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("purchase-drafts", Name = "inventory-optimization.purchase-drafts.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> PurchaseDrafts(
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPurchaseDraftsQuery(page, perPage), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result));
    }

    /// <summary>Creates one purchase requisition draft from suggested quantities.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("purchase-drafts", Name = "inventory-optimization.purchase-drafts.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> CreatePurchaseDrafts([FromBody] CreatePurchaseDraftsCommand body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return CreatePurchaseDraftsCoreAsync(body, cancellationToken);
    }

    private async Task<IActionResult> BulkApproveCoreAsync(TransferIdsBody body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new BulkApproveTransferSuggestionsCommand(body.Ids), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "transfers_bulk_approved", "Transfers processed.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> CreatePurchaseDraftsCoreAsync(CreatePurchaseDraftsCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body, cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "purchase_draft_created", "Requisition draft created.", StatusCodes.Status201Created, cancellationToken).ConfigureAwait(false);
    }
}
