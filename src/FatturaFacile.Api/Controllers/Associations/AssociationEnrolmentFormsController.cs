// <copyright file="AssociationEnrolmentFormsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Associations.Applications;
using FatturaFacile.Application.Associations.EnrolmentForms;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>Enrolment forms, their documents and the files uploaded with applications.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationEnrolmentFormsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    /// <summary>Removes a document from a form.</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpDelete("enrolment-form-documents/{id:guid}", Name = "associations.enrolment-form-documents.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveDocument(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new RemoveFormDocumentCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Lists the enrolment forms (grid protocol).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("enrolment-forms", Name = "associations.enrolment-forms.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EnrolmentFormDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListEnrolmentFormsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("associations.messages.forms_loaded", "Enrolment forms retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates an enrolment form and its public link.</summary>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("enrolment-forms", Name = "associations.enrolment-forms.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EnrolmentFormDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Store([FromBody] EnrolmentFormFields payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return StoreCoreAsync(payload, cancellationToken);
    }

    /// <summary>Shows an enrolment form.</summary>
    /// <param name="id">The form.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("enrolment-forms/{id:guid}", Name = "associations.enrolment-forms.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<EnrolmentFormDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetEnrolmentFormQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.form_loaded", "Enrolment form retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Updates an enrolment form.</summary>
    /// <param name="id">The form.</param>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("enrolment-forms/{id:guid}", Name = "associations.enrolment-forms.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EnrolmentFormDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Update(Guid id, [FromBody] EnrolmentFormFields payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return UpdateCoreAsync(id, payload, cancellationToken);
    }

    /// <summary>Deletes an enrolment form.</summary>
    /// <param name="id">The form.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpDelete("enrolment-forms/{id:guid}", Name = "associations.enrolment-forms.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteEnrolmentFormCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Adds a required, optional or download-only document to a form.</summary>
    /// <param name="id">The form.</param>
    /// <param name="title">The title.</param>
    /// <param name="mode">required, optional or download_only.</param>
    /// <param name="sortOrder">The position.</param>
    /// <param name="file">The attached file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("enrolment-forms/{id:guid}/documents", Name = "associations.enrolment-forms.documents.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    [ProducesResponseType<ApiResponse<EnrolmentFormDocumentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreDocument(Guid id, [FromForm(Name = "title")] string? title, [FromForm(Name = "mode")] string? mode, [FromForm(Name = "sort_order")] int? sortOrder, IFormFile? file, CancellationToken cancellationToken)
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

        var result = await mediator.Send(new AddFormDocumentCommand(id, title, mode, sortOrder, file?.FileName, content), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.form_document_added", "Document added", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Downloads a document uploaded with an application.</summary>
    /// <param name="id">The upload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("enrolment-uploads/{id:guid}/download", Name = "associations.enrolment-uploads.download")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DownloadUpload(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DownloadEnrolmentUploadQuery(id), cancellationToken).ConfigureAwait(false);
        return File(result.Content.ToArray(), result.ContentType, result.FileName);
    }

    private async Task<IActionResult> StoreCoreAsync(EnrolmentFormFields payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SaveEnrolmentFormCommand(Id: null, payload), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.form_saved", "Enrolment form saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> UpdateCoreAsync(Guid id, EnrolmentFormFields payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SaveEnrolmentFormCommand(id, payload), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.form_saved", "Enrolment form saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
