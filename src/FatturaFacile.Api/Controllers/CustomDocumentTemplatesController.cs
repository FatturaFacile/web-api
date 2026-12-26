// <copyright file="CustomDocumentTemplatesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CustomFields;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.CustomFields;
using FatturaFacile.Application.CustomFields.Printing;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The template and PDF of a single document.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="texts">The texts.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(CustomFieldRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CustomDocumentTemplatesController(ISender mediator, CustomFieldTexts texts) : ControllerBase
{
    private const string InvoicingModule = "invoicing";

    /// <summary>Renders the PDF of a document with its template.</summary>
    /// <param name="documentType">The documentType.</param>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The template identifier is not one.</exception>
    [HttpGet("documents/{documentType:regex(^(invoice|quote|delivery_note)$)}/{id:guid}/pdf", Name = "getCustomDocumentPdf")]
    [ModuleAccess(InvoicingModule)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCustomDocumentPdf(
        string documentType,
        Guid id,
        CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        var wanted = reader.ReadText("template_id");
        var templateId = Guid.Empty;
        if (!string.IsNullOrEmpty(wanted) && !Guid.TryParse(wanted, out templateId))
        {
            throw CustomPrintTemplateErrors.TemplateNotFound();
        }

        var query = new GetCustomDocumentPdfQuery(documentType, id, templateId == Guid.Empty ? null : templateId, reader.ReadText("locale"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        Response.Headers.ContentDisposition = "inline; filename=\"" + result.FileName + "\"";
        return File(result.Content.ToArray(), result.ContentType);
    }

    /// <summary>Chooses or clears the template of a document.</summary>
    /// <param name="documentType">The documentType.</param>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    /// <exception cref="RequestValidationException">The template field was not sent.</exception>
    [HttpPut("documents/{documentType:regex(^(invoice|quote|delivery_note)$)}/{id:guid}/template", Name = "assignCustomDocumentTemplate")]
    [ModuleAccess(InvoicingModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PrintTemplateAssignment>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> AssignCustomDocumentTemplate(
        string documentType,
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<AssignCustomDocumentTemplateCommand> validator,
        CancellationToken cancellationToken)
    {
        var (command, present) = await CustomPrintPayload.AssignAsync(documentType, id, body, validator, cancellationToken).ConfigureAwait(false);
        if (!present)
        {
            const string Field = "print_template_id";
            var required = await texts.ValidationAsync("present", Field, cancellationToken).ConfigureAwait(false);
            throw new RequestValidationException(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [Field] = [required] });
        }

        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await texts.MessageAsync("template_assigned", cancellationToken).ConfigureAwait(false)));
    }
}
