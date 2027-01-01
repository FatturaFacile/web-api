// <copyright file="SupplierPortalDocumentsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.SupplierPortals;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SupplierPortals;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>Supplier documents and profile changes, module "supplier_portal".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/supplier-portal")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SupplierPortalDocumentsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The submitted documents.</summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="status">The status.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="requirementId">The requirement.</param>
    /// <param name="expiringWithinDays">The expiry window.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("documents", Name = "supplier-portal.documents.index")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index([FromQuery(Name = "supplier_id")] Guid? supplierId, [FromQuery] string? status, [FromQuery] int? page, [FromQuery(Name = "per_page")] int? perPage, [FromQuery(Name = "requirement_id")] Guid? requirementId, [FromQuery(Name = "expiring_within_days")] int? expiringWithinDays, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListDocumentSubmissionsQuery(supplierId, status, page, perPage, requirementId, expiringWithinDays), cancellationToken).ConfigureAwait(false)));

    /// <summary>Stores a document of a supplier.</summary>
    /// <param name="form">The form.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("documents", Name = "supplier-portal.documents.store")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> Store([FromForm] SupplierDocumentForm form, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new StoreSupplierDocumentCommand(form?.SupplierId ?? Guid.Empty, await SupplierDocumentForm.ReadAsync(form, cancellationToken).ConfigureAwait(false)), cancellationToken).ConfigureAwait(false), StatusCodes.Status201Created).ConfigureAwait(false);

    /// <summary>Accepts a document.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("documents/{id:guid}/accept", Name = "supplier-portal.documents.accept")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Accept(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] AcceptDocumentInput? input, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new ReviewSupplierDocumentCommand(id, Accept: true, Reason: null, input) { ReviewerNotes = input?.ReviewerNotes }, cancellationToken).ConfigureAwait(false), StatusCodes.Status200OK).ConfigureAwait(false);

    /// <summary>Rejects a document.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("documents/{id:guid}/reject", Name = "supplier-portal.documents.reject")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(Guid id, [FromBody] RejectDocumentInput input, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new ReviewSupplierDocumentCommand(id, Accept: false, input?.Reason) { ReviewerNotes = input?.ReviewerNotes }, cancellationToken).ConfigureAwait(false), StatusCodes.Status200OK).ConfigureAwait(false);

    /// <summary>Downloads a document.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("documents/{id:guid}/download", Name = "supplier-portal.documents.download")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetSupplierDocumentFileQuery(id), cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Shows a document inline.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("documents/{id:guid}/preview", Name = "supplier-portal.documents.preview")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Preview(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetSupplierDocumentFileQuery(id), cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content.ToArray(), file.ContentType);
    }

    /// <summary>The change requests.</summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="status">The status.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("profile-changes", Name = "supplier-portal.profile-changes.index")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Changes([FromQuery(Name = "supplier_id")] Guid? supplierId, [FromQuery] string? status, [FromQuery] int? page, [FromQuery(Name = "per_page")] int? perPage, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListProfileChangesQuery(status, page, perPage, supplierId), cancellationToken).ConfigureAwait(false)));

    /// <summary>Applies a change request.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("profile-changes/{id:guid}/approve", Name = "supplier-portal.profile-changes.approve")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ApproveChange(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] ProfileDecisionInput? input, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new ReviewProfileChangeCommand(id, Approve: true, input?.Note), cancellationToken).ConfigureAwait(false), StatusCodes.Status200OK).ConfigureAwait(false);

    /// <summary>Rejects a change request.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("profile-changes/{id:guid}/reject", Name = "supplier-portal.profile-changes.reject")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RejectChange(Guid id, [FromBody] ProfileDecisionInput input, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new ReviewProfileChangeCommand(id, Approve: false, input?.Note), cancellationToken).ConfigureAwait(false), StatusCodes.Status200OK).ConfigureAwait(false);

    private async Task<IActionResult> SavedAsync<T>(T result, int status)
    {
        var message = await messages.TranslateAsync("supplier_portal.messages.saved", "Saved", HttpContext.RequestAborted).ConfigureAwait(false);
        return StatusCode(status, ApiResponse.Success(result, message));
    }
}
