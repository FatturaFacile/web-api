// <copyright file="HumanResourcesDocumentsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.HumanResources;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.HumanResources.Documents;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;

namespace FatturaFacile.Api.Controllers;

/// <summary>The personnel file of the employees (Laravel module 18_HumanResources).</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/hr")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class HumanResourcesDocumentsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "hr";

    /// <summary>Lists the current documents of an employee.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("employees/{id:guid}/documents", Name = "hr.employee-documents.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EmployeeDocumentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Index(Guid id, CancellationToken cancellationToken)
    {
        var grid = GridRequestReader.Read(Request.Query);
        var result = await mediator.Send(new ListEmployeeDocumentsQuery(id, grid), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("hr.message.documents", "Documents", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Uploads a document to the personnel file.</summary>
    /// <param name="id">The record.</param>
    /// <param name="upload">The uploaded file.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("employees/{id:guid}/documents", Name = "hr.employee-documents.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<EmployeeDocumentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> Store(Guid id, [FromForm(Name = "file")] IFormFile? upload, [FromServices] IValidator<UploadEmployeeDocumentCommand> validator, CancellationToken cancellationToken)
    {
        var form = await Request.ReadFormAsync(cancellationToken).ConfigureAwait(false);
        var command = await HrDocumentPayload.UploadAsync(id, upload, form, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.document_saved", "Document stored", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Downloads the file of a document.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="inline">Show a PDF or image in the browser.</param>
    /// <returns>The response.</returns>
    [HttpGet("employee-documents/{id:guid}/download", Name = "hr.employee-documents.download")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Download(Guid id, CancellationToken cancellationToken, [FromQuery] bool inline = false)
    {
        var file = await mediator.Send(new DownloadEmployeeDocumentQuery(id), cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        if (inline && (string.Equals(file.ContentType, "application/pdf", StringComparison.Ordinal) || file.ContentType.StartsWith("image/", StringComparison.Ordinal)))
        {
            var disposition = new ContentDispositionHeaderValue("inline");
            disposition.SetHttpFileName(file.FileName);
            Response.Headers.ContentDisposition = disposition.ToString();
            return File(file.Content.ToArray(), file.ContentType);
        }

        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Removes a document.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("employee-documents/{id:guid}", Name = "hr.employee-documents.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteEmployeeDocumentCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Lists every version of a document, oldest first.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("employee-documents/{id:guid}/versions", Name = "hr.employee-documents.versions.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EmployeeDocumentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Versions(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListDocumentVersionsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.document_versions", "Document versions", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Uploads a new version of a contract, amendment or payslip.</summary>
    /// <param name="id">The record.</param>
    /// <param name="upload">The uploaded file.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("employee-documents/{id:guid}/versions", Name = "hr.employee-documents.versions.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<EmployeeDocumentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> StoreVersion(Guid id, [FromForm(Name = "file")] IFormFile? upload, [FromServices] IValidator<AddDocumentVersionCommand> validator, CancellationToken cancellationToken)
    {
        var form = await Request.ReadFormAsync(cancellationToken).ConfigureAwait(false);
        var command = await HrDocumentPayload.VersionAsync(id, upload, form, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.document_version_saved", "New version stored", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}
