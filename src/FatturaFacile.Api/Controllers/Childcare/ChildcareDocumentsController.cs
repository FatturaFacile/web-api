// <copyright file="ChildcareDocumentsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Childcare;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Childcare;

/// <summary>The virtual folder of each child and the forms every child must return.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/childcare")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ChildcareDocumentsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "childcare";

    /// <summary>Lists the forms every child must return.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("document-requirements", Name = "childcare.document-requirements.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ChildcareDocumentRequirementDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Requirements(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListChildcareDocumentRequirementsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("childcare.messages.requirements_loaded", "Required forms retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Defines a form every child must return.</summary>
    /// <param name="command">The values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("document-requirements", Name = "childcare.document-requirements.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ChildcareDocumentRequirementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreRequirement([FromBody] CreateChildcareDocumentRequirementCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("childcare.messages.requirement_created", "Required form defined", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Returns the folder of a child.</summary>
    /// <param name="id">The child.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("children/{id:guid}/documents", Name = "childcare.children.documents.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ChildcareChildDocumentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Index(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListChildcareChildDocumentsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("childcare.messages.documents_loaded", "Documents retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Puts a document in the folder of a child; without a file it is requested from the family.</summary>
    /// <param name="id">The child.</param>
    /// <param name="title">The title.</param>
    /// <param name="requirementId">The form it answers.</param>
    /// <param name="file">A PDF, JPEG or PNG of at most 10 MB.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("children/{id:guid}/documents", Name = "childcare.children.documents.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<ChildcareChildDocumentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> Store(Guid id, [FromForm(Name = "title")] string? title, [FromForm(Name = "requirement_id")] Guid? requirementId, IFormFile? file, CancellationToken cancellationToken)
    {
        ReadOnlyMemory<byte>? content = null;
        if (file is not null)
        {
            var buffer = new MemoryStream();
            await using (buffer.ConfigureAwait(false))
            {
                await file.CopyToAsync(buffer, cancellationToken).ConfigureAwait(false);
                content = buffer.ToArray();
            }
        }

        var result = await mediator.Send(new AddChildcareChildDocumentCommand(id, title, requirementId, content), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("childcare.messages.document_added", "Document added", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Downloads the file of a document.</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("documents/{id:guid}/download", Name = "childcare.documents.download")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadChildcareDocumentQuery(id), cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Returns, per active child, the mandatory forms not yet returned or signed.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("documents/outstanding", Name = "childcare.documents.outstanding")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ChildcareOutstandingDocumentsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Outstanding(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetChildcareOutstandingDocumentsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("childcare.messages.outstanding_loaded", "Outstanding forms retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
