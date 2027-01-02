// <copyright file="SupplierPortalOrderCollaborationController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.SupplierPortals;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SupplierPortals;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>The buyer side of the order collaboration: change proposals and shared technical files.</summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/supplier-portal")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SupplierPortalOrderCollaborationController(ISender mediator) : ControllerBase
{
    /// <summary>Lists the change proposals of the suppliers.</summary>
    /// <param name="status">The status.</param>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="purchaseOrderId">The order.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The query string filters.")]
    [HttpGet("change-proposals", Name = "supplier-portal.change-proposals.index")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Proposals([FromQuery] string? status, [FromQuery(Name = "supplier_id")] Guid? supplierId, [FromQuery(Name = "purchase_order_id")] Guid? purchaseOrderId, [FromQuery] int? page, [FromQuery(Name = "per_page")] int? perPage, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListChangeProposalsQuery(status, supplierId, purchaseOrderId, page, perPage), cancellationToken).ConfigureAwait(false)));

    /// <summary>Shows a change proposal.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("change-proposals/{id:guid}", Name = "supplier-portal.change-proposals.show")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Proposal(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetChangeProposalQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Approves a change proposal and amends the order.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The decision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("change-proposals/{id:guid}/approve", Name = "supplier-portal.change-proposals.approve")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] ProposalDecisionInput? input, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new DecideChangeProposalCommand(id, Approve: true, input?.Reason), cancellationToken).ConfigureAwait(false)));

    /// <summary>Rejects a change proposal.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The decision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("change-proposals/{id:guid}/reject", Name = "supplier-portal.change-proposals.reject")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] ProposalDecisionInput? input, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new DecideChangeProposalCommand(id, Approve: false, input?.Reason), cancellationToken).ConfigureAwait(false)));

    /// <summary>Lists the files shared on a purchase order.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("purchase-orders/{id:guid}/attachments", Name = "supplier-portal.order-attachments.index")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Attachments(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListOrderAttachmentsQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Uploads a technical file and shares it with the supplier.</summary>
    /// <param name="id">The order.</param>
    /// <param name="form">The file and what it is.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("purchase-orders/{id:guid}/attachments", Name = "supplier-portal.order-attachments.store")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(OrderCollaborationRules.MaxAttachmentBytes + 65536)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> Upload(Guid id, [FromForm] OrderAttachmentForm form, CancellationToken cancellationToken)
    {
        var command = await OrderAttachmentForm.ToCommandAsync(id, form, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(await mediator.Send(command, cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Shares a file already attached to the order, for a line or the whole order.</summary>
    /// <param name="id">The order.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("purchase-orders/{id:guid}/attachments/share", Name = "supplier-portal.order-attachments.share")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Share(Guid id, [FromBody] ShareOrderAttachmentInput input, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, ApiResponse.Success(await mediator.Send(new ShareOrderAttachmentCommand(id, input), cancellationToken).ConfigureAwait(false)));

    /// <summary>Stops sharing a file.</summary>
    /// <param name="id">The shared file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpDelete("order-attachment-shares/{id:guid}", Name = "supplier-portal.order-attachments.destroy")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Unshare(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new RemoveOrderAttachmentCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
