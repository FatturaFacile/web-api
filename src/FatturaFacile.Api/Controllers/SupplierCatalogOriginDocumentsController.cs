// <copyright file="SupplierCatalogOriginDocumentsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.SupplierCatalogs;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SupplierCatalogs;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The proofs of origin, module "supplier_catalog".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(SupplierCatalogHttp.Route + "/origin-documents")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SupplierCatalogOriginDocumentsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The proofs.</summary>
    /// <param name="supplierId">The supplier id.</param>
    /// <param name="documentType">The document type.</param>
    /// <param name="status">The status.</param>
    /// <param name="expiringWithinDays">The expiring within days.</param>
    /// <param name="page">The page number.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("", Name = "supplier-catalog.origin-documents.index")]
    [ModuleAccess(SupplierCatalogHttp.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "supplier_id")] Guid? supplierId,
        [FromQuery(Name = "document_type")] string? documentType,
        [FromQuery] string? status,
        [FromQuery(Name = "expiring_within_days")] int? expiringWithinDays,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListOriginDocumentsQuery(supplierId, documentType, status, expiringWithinDays, page, perPage), cancellationToken).ConfigureAwait(false)));

    /// <summary>The expired and expiring proofs.</summary>
    /// <param name="days">The days.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("expiring", Name = "supplier-catalog.origin-documents.expiring")]
    [ModuleAccess(SupplierCatalogHttp.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Expiring([FromQuery] int? days, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListExpiringOriginDocumentsQuery(days), cancellationToken).ConfigureAwait(false)));

    /// <summary>One proof.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("{id:guid}", Name = "supplier-catalog.origin-documents.show")]
    [ModuleAccess(SupplierCatalogHttp.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetOriginDocumentQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Downloads the file of a proof.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("{id:guid}/file", Name = "supplier-catalog.origin-documents.file")]
    [ModuleAccess(SupplierCatalogHttp.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetOriginDocumentFileQuery(id), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Registers a proof.</summary>
    /// <param name="form">The multipart form.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    [HttpPost("", Name = "supplier-catalog.origin-documents.store")]
    [ModuleAccess(SupplierCatalogHttp.Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Store([FromForm] OriginDocumentForm form, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(form);
        return StoreCoreAsync(form, cancellationToken);
    }

    /// <summary>Changes a proof; a multipart POST, as the file may be replaced.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="form">The multipart form.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    [HttpPost("{id:guid}", Name = "supplier-catalog.origin-documents.update")]
    [ModuleAccess(SupplierCatalogHttp.Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Update(Guid id, [FromForm] OriginDocumentForm form, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(form);
        return UpdateCoreAsync(id, form, cancellationToken);
    }

    /// <summary>Deletes a proof.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpDelete("{id:guid}", Name = "supplier-catalog.origin-documents.destroy")]
    [ModuleAccess(SupplierCatalogHttp.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteOriginDocumentCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_catalog.messages.origin_document_deleted", "Proof of origin deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    private async Task<IActionResult> StoreCoreAsync(OriginDocumentForm form, CancellationToken cancellationToken)
    {
        var input = await form.ToInputAsync(cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(new SaveOriginDocumentCommand(Id: null, input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_catalog.messages.origin_document_saved", "Proof of origin saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    private async Task<IActionResult> UpdateCoreAsync(Guid id, OriginDocumentForm form, CancellationToken cancellationToken)
    {
        var input = await form.ToInputAsync(cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(new SaveOriginDocumentCommand(id, input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_catalog.messages.origin_document_saved", "Proof of origin saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
