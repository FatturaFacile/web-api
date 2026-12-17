// <copyright file="QualityEvidenceController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Middleware;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Quality;
using FatturaFacile.Api.Sdi;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Quality.Evidence;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;

namespace FatturaFacile.Api.Controllers;

/// <summary>The photos and documents of the non-conformities and actions, module "quality".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/quality")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class QualityEvidenceController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "quality";

    private const long UploadLimit = 11 * 1024 * 1024;

    /// <summary>Lists the evidence of a non-conformity.</summary>
    /// <param name="id">The non-conformity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("nonconformities/{id:guid}/evidence", Name = "quality.evidence.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EvidenceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Index(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListEvidenceQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.evidence_list", "Evidence", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Attaches a file to a non-conformity (multipart).</summary>
    /// <param name="id">The record.</param>
    /// <param name="file">The file.</param>
    /// <param name="caption">The caption.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
#pragma warning disable S5693 // Evidence of 10 MB at most, validated by the command.
    [RequestSizeLimit(UploadLimit)]
    [RequestFormLimits(MultipartBodyLengthLimit = UploadLimit)]
#pragma warning restore S5693
    [Consumes("multipart/form-data")]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    [HttpPost("nonconformities/{id:guid}/evidence", Name = "quality.evidence.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EvidenceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(Guid id, IFormFile? file, [FromForm] string? caption, CancellationToken cancellationToken)
    {
        var upload = await QualityEvidencePayload.ReadFileAsync(file, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(new AttachNonconformityEvidenceCommand(id, upload, caption), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.evidence_saved", "Evidence saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Attaches a file to an action (multipart).</summary>
    /// <param name="id">The record.</param>
    /// <param name="file">The file.</param>
    /// <param name="caption">The caption.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
#pragma warning disable S5693 // Evidence of 10 MB at most, validated by the command.
    [RequestSizeLimit(UploadLimit)]
    [RequestFormLimits(MultipartBodyLengthLimit = UploadLimit)]
#pragma warning restore S5693
    [Consumes("multipart/form-data")]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    [HttpPost("capa-actions/{id:guid}/evidence", Name = "quality.evidence.store-capa")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EvidenceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreForCapa(Guid id, IFormFile? file, [FromForm] string? caption, CancellationToken cancellationToken)
    {
        var upload = await QualityEvidencePayload.ReadFileAsync(file, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(new AttachCapaEvidenceCommand(id, upload, caption), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.evidence_saved", "Evidence saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Downloads an evidence file; images and PDF files can be shown inline.</summary>
    /// <param name="evidenceId">The evidence.</param>
    /// <param name="disposition">"inline" or "attachment"; images are inline by default.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("evidence/{evidenceId:guid}/file", Name = "quality.evidence.file")]
    [ModuleAccess(Module)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "application/octet-stream")]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> File(Guid evidenceId, [FromQuery] string? disposition, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetEvidenceFileQuery(evidenceId), cancellationToken).ConfigureAwait(false);
        var image = file.MimeType.StartsWith("image/", StringComparison.Ordinal);
        var inline = (image || string.Equals(file.MimeType, "application/pdf", StringComparison.Ordinal))
            && string.Equals(disposition ?? (image ? "inline" : "attachment"), "inline", StringComparison.Ordinal);
        var header = new ContentDispositionHeaderValue(inline ? "inline" : "attachment");
        header.SetHttpFileName(file.FileName);
        Response.Headers.ContentDisposition = header.ToString();
        Response.Headers.XContentTypeOptions = "nosniff";
        HttpContext.Items[SecurityHeadersMiddleware.ContentSecurityPolicyItem] = SdiHtmlResponse.ContentSecurityPolicy;
        return File(file.Content.ToArray(), file.MimeType);
    }

    /// <summary>Changes the caption of an evidence.</summary>
    /// <param name="evidenceId">The evidence.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("evidence/{evidenceId:guid}", Name = "quality.evidence.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EvidenceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid evidenceId, [FromBody] JsonElement body, [FromServices] IValidator<UpdateEvidenceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityEvidencePayload.CaptionAsync(evidenceId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.evidence_saved", "Evidence saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Removes an evidence; the file is kept.</summary>
    /// <param name="evidenceId">The evidence.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("evidence/{evidenceId:guid}", Name = "quality.evidence.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid evidenceId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteEvidenceCommand(evidenceId), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

}
