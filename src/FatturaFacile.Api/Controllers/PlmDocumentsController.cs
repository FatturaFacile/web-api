// <copyright file="PlmDocumentsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Middleware;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Plm;
using FatturaFacile.Api.Sdi;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Plm.Documents;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Plm;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The technical document vault, module "plm".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/plm")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PlmDocumentsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "plm";

    private const int UploadLimit = DocumentUploadRules.MaxBytes + (1024 * 1024);

    /// <summary>Lists the documents by code.</summary>
    /// <param name="mfgItemId">The item.</param>
    /// <param name="revisionId">The revision.</param>
    /// <param name="category">The category.</param>
    /// <param name="status">The status.</param>
    /// <param name="search">The text in code or title.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("documents", Name = "plm.documents.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DocumentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery(Name = "mfg_item_id")] string? mfgItemId, [FromQuery(Name = "revision_id")] string? revisionId, [FromQuery(Name = "category")] string? category, [FromQuery(Name = "status")] string? status, [FromQuery(Name = "search")] string? search, CancellationToken cancellationToken)
    {
        var query = new ListDocumentsQuery(GridRequestReader.Read(Request.Query), mfgItemId, revisionId, category, status, search);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("plmApi.message.documents", "Technical documents", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a document with its first file (multipart).</summary>
    /// <param name="form">The form.</param>
    /// <param name="file">The file.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("documents", Name = "plm.documents.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
#pragma warning disable S5693 // Technical files of 50 MB at most, validated by the command.
    [RequestSizeLimit(UploadLimit)]
    [RequestFormLimits(MultipartBodyLengthLimit = UploadLimit)]
#pragma warning restore S5693
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    [ProducesResponseType<ApiResponse<DocumentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(IFormCollection form, IFormFile? file, [FromServices] IValidator<CreateDocumentCommand> validator, CancellationToken cancellationToken)
    {
        var upload = await PlmDocumentPayload.ReadFileAsync(file, cancellationToken).ConfigureAwait(false);
        var command = await PlmDocumentPayload.CreateAsync(form, upload, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("plmApi.message.document_saved", "Technical document saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Compares the documents of two revisions.</summary>
    /// <param name="fromRevisionId">The older revision.</param>
    /// <param name="toRevisionId">The newer revision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("documents-compare", Name = "plm.documents.compare")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<DocumentComparisonDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Compare([FromQuery(Name = "from_revision_id")] string? fromRevisionId, [FromQuery(Name = "to_revision_id")] string? toRevisionId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CompareDocumentsQuery(fromRevisionId, toRevisionId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("plmApi.message.document_comparison", "Document comparison", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reads a document with its versions and audit trail.</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("documents/{id:guid}", Name = "plm.documents.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<DocumentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetDocumentQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("plmApi.message.document", "Technical document", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes the title, category or description of a document.</summary>
    /// <param name="id">The document.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("documents/{id:guid}", Name = "plm.documents.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DocumentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateDocumentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PlmDocumentPayload.UpdateAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("plmApi.message.document_saved", "Technical document saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a document that was never approved.</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("documents/{id:guid}", Name = "plm.documents.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteDocumentCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Uploads a new file version (multipart).</summary>
    /// <param name="id">The document.</param>
    /// <param name="form">The form.</param>
    /// <param name="file">The file.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("documents/{id:guid}/versions", Name = "plm.documents.versions.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
#pragma warning disable S5693 // Technical files of 50 MB at most, validated by the command.
    [RequestSizeLimit(UploadLimit)]
    [RequestFormLimits(MultipartBodyLengthLimit = UploadLimit)]
#pragma warning restore S5693
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    [ProducesResponseType<ApiResponse<DocumentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreVersion(Guid id, IFormCollection form, IFormFile? file, [FromServices] IValidator<AddDocumentVersionCommand> validator, CancellationToken cancellationToken)
    {
        var upload = await PlmDocumentPayload.ReadFileAsync(file, cancellationToken).ConfigureAwait(false);
        var command = await PlmDocumentPayload.VersionAsync(id, form, upload, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("plmApi.message.document_saved", "Technical document saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Downloads a file version, or previews it with inline=1; the checksum is verified.</summary>
    /// <param name="id">The document.</param>
    /// <param name="number">The version number.</param>
    /// <param name="inline">The inline flag.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("documents/{id:guid}/versions/{number:int}/download", Name = "plm.documents.versions.download")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Download(Guid id, int number, [FromQuery(Name = "inline")] string? inline, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadDocumentVersionQuery(id, number), cancellationToken).ConfigureAwait(false);
        var preview = (string.Equals(inline, "1", StringComparison.Ordinal) || string.Equals(inline, "true", StringComparison.OrdinalIgnoreCase)) && PlmVocabulary.PreviewableExtensions.Contains(file.Extension, StringComparer.Ordinal);
        Response.Headers.ContentDisposition = $"{(preview ? "inline" : "attachment")}; filename=\"{file.FileName}\"";
        Response.Headers.XContentTypeOptions = "nosniff";
        HttpContext.Items[SecurityHeadersMiddleware.ContentSecurityPolicyItem] = SdiHtmlResponse.ContentSecurityPolicy;
        Response.Headers["X-Checksum-Sha256"] = file.ChecksumSha256;
        return File(file.Content.ToArray(), preview && file.MimeType is { } type ? type : "application/octet-stream");
    }

    /// <summary>Submits a draft document for approval.</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("documents/{id:guid}/submit", Name = "plm.documents.submit")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DocumentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Submit(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SubmitDocumentCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("plmApi.message.document_submitted", "Technical document submitted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Approves or rejects a document in review; a rejection needs a comment.</summary>
    /// <param name="id">The document.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("documents/{id:guid}/decide", Name = "plm.documents.decide")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DocumentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Decide(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<DecideDocumentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PlmDocumentPayload.DecisionAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("plmApi.message.document_decided", "Decision recorded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Retires an approved document.</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("documents/{id:guid}/obsolete", Name = "plm.documents.obsolete")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DocumentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Obsolete(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ObsoleteDocumentCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("plmApi.message.document_obsoleted", "Technical document made obsolete", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
