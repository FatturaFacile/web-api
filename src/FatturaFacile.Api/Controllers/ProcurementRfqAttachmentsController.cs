// <copyright file="ProcurementRfqAttachmentsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The technical attachments of a request for quotation.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated response messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ProcurementModule.Route + "/rfqs/{rfqId:guid}/attachments")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProcurementRfqAttachmentsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Uploads an attachment (multipart "file" and optional "is_visible_to_suppliers").
    /// </summary>
    /// <param name="rfqId">The RFQ.</param>
    /// <param name="upload">The uploaded file.</param>
    /// <param name="visible">The "is_visible_to_suppliers" form field.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored attachment.</returns>
    [HttpPost("", Name = "procurement.rfqs.attachments.store")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<RfqAttachmentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> Store(Guid rfqId, [FromForm(Name = "file")] IFormFile? upload, [FromForm(Name = "is_visible_to_suppliers")] string? visible, CancellationToken cancellationToken)
    {
        var file = await RfqUploads.ReadAsync(upload, cancellationToken).ConfigureAwait(false);
        var command = new StoreRfqAttachmentCommand(rfqId, file, RfqUploads.Flag(visible, fallback: true));
        var attachment = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.rfq_attachment_stored", "Attachment uploaded successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(attachment, message));
    }

    /// <summary>
    /// Shows or hides an attachment to the invited suppliers.
    /// </summary>
    /// <param name="rfqId">The RFQ.</param>
    /// <param name="attachmentId">The attachment.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated attachment.</returns>
    [HttpPatch("{attachmentId:guid}", Name = "procurement.rfqs.attachments.update")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RfqAttachmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid rfqId, Guid attachmentId, [FromBody] JsonElement body, [FromServices] IValidator<UpdateRfqAttachmentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateRfqAttachmentCommand(rfqId, attachmentId, reader.ReadBoolean(body, "is_visible_to_suppliers").Value);
        _ = await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false);
        var attachment = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.rfq_attachment_updated", "Attachment updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(attachment, message));
    }

    /// <summary>
    /// Deletes an attachment and its file.
    /// </summary>
    /// <param name="rfqId">The RFQ.</param>
    /// <param name="attachmentId">The attachment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{attachmentId:guid}", Name = "procurement.rfqs.attachments.destroy")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid rfqId, Guid attachmentId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteRfqAttachmentCommand(rfqId, attachmentId), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>
    /// Downloads an attachment.
    /// </summary>
    /// <param name="rfqId">The RFQ.</param>
    /// <param name="attachmentId">The attachment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("{attachmentId:guid}/download", Name = "procurement.rfqs.attachments.download")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid rfqId, Guid attachmentId, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadRfqAttachmentQuery(rfqId, attachmentId), cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
