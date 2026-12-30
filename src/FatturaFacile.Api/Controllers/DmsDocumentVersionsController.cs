// <copyright file="DmsDocumentVersionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.DocumentManagement;
using FatturaFacile.Api.Middleware;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The versions of a document: the list, new versions, the comparison and the downloads.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/dms/documents/{id:guid}/versions")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DmsDocumentVersionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "documents";

    /// <summary>Lists the versions of a document, newest first.</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("", Name = "dms.versions.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DmsDocumentVersionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Index(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListDocumentVersionsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("dms.message.versions_listed", "Versions loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Stores a file as the next version of a document; the current file again is refused (409) and so are a legal hold and a lock held by another user (422). Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The document.</param>
    /// <param name="upload">The file.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("", Name = "dms.versions.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<DmsDocumentVersionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> Store(Guid id, [FromForm(Name = "file")] IFormFile? upload, [FromServices] IValidator<AddDocumentVersionCommand> validator, CancellationToken cancellationToken)
    {
        var form = await Request.ReadFormAsync(cancellationToken).ConfigureAwait(false);
        var command = await DmsDocumentPayload.AddVersionAsync(id, upload, form, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("dms.message.version_added", "Version added.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Compares two versions of a document by number (from and to are required).</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("compare", Name = "dms.versions.compare")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<DmsVersionComparisonDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Compare(Guid id, CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new CompareDocumentVersionsQuery(id, query.ReadInt("from"), query.ReadInt("to"));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("dms.message.versions_compared", "Versions compared.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads the decrypted file of a version; the download is written to the audit ledger.</summary>
    /// <param name="id">The document.</param>
    /// <param name="versionId">The version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("{versionId:guid}/download", Name = "dms.versions.download")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid id, Guid versionId, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetDocumentVersionFileQuery(id, versionId, Inline: false), cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Shows the file of a version in the browser; only PDF files, pictures and plain text can be previewed (422 otherwise). The preview is written to the audit ledger.</summary>
    /// <param name="id">The document.</param>
    /// <param name="versionId">The version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("{versionId:guid}/preview", Name = "dms.versions.preview")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview(Guid id, Guid versionId, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetDocumentVersionFileQuery(id, versionId, Inline: true), cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        HttpContext.Items[SecurityHeadersMiddleware.ContentSecurityPolicyItem] = "default-src 'none'; sandbox";
        Response.Headers.ContentDisposition = $"inline; filename*=UTF-8''{Uri.EscapeDataString(file.FileName)}";
        return File(file.Content.ToArray(), file.ContentType);
    }
}
