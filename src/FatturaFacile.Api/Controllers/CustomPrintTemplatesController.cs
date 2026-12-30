// <copyright file="CustomPrintTemplatesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Encodings.Web;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CustomFields;
using FatturaFacile.Api.Middleware;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.CustomFields;
using FatturaFacile.Application.CustomFields.Printing;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The print templates of documents.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="texts">The texts.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(CustomFieldRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CustomPrintTemplatesController(ISender mediator, CustomFieldTexts texts) : ControllerBase
{
    private const string InvoicingModule = "invoicing";

    private static readonly JsonSerializerOptions Download = new() { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    /// <summary>Lists the print templates.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("print-templates", Name = "listCustomPrintTemplates")]
    [ModuleAccess(CustomFieldRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PrintTemplateDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListCustomPrintTemplates(
        CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        var query = new ListCustomPrintTemplatesQuery(
            reader.ReadText("document_type"),
            reader.ReadText("language"),
            reader.ReadText("brand"),
            reader.ReadText("product_line"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await texts.MessageAsync("listed", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Creates a print template.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("print-templates", Name = "createCustomPrintTemplate")]
    [ModuleAccess(CustomFieldRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PrintTemplateDto>>(StatusCodes.Status201Created)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> CreateCustomPrintTemplate(
        [FromBody] JsonElement body,
        [FromServices] IValidator<CreateCustomPrintTemplateCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await CustomPrintPayload.CreateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await texts.MessageAsync("template_saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Imports an exported print template.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("print-templates/import", Name = "importCustomPrintTemplate")]
    [ModuleAccess(CustomFieldRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PrintImportResult>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> ImportCustomPrintTemplate(
        [FromBody] JsonElement body,
        [FromServices] IValidator<ImportCustomPrintTemplateCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await CustomPrintPayload.ImportAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await texts.MessageAsync("template_imported", cancellationToken).ConfigureAwait(false);
        return string.Equals(result.Status, "created", StringComparison.Ordinal)
            ? StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message))
            : Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Renders a preview as PDF or HTML.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="authorization">The authorization.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("print-templates/preview", Name = "previewCustomPrintTemplate")]
    [ModuleAccess(CustomFieldRoutes.Module)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> PreviewCustomPrintTemplate(
        [FromBody] JsonElement body,
        [FromServices] IValidator<PreviewCustomPrintTemplateQuery> validator,
        [FromServices] IAuthorizationService authorization,
        CancellationToken cancellationToken)
    {
        var query = await CustomPrintPayload.PreviewAsync(body, validator, cancellationToken).ConfigureAwait(false);

        // A preview with a real document shows its data, which needs the right to read documents.
        if (query.DocumentId is not null
            && !(await authorization.AuthorizeAsync(User, resource: null, new ModuleAccessRequirement(InvoicingModule, ModuleAccessLevel.Read)).ConfigureAwait(false)).Succeeded)
        {
            return Forbid();
        }

        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (string.Equals(result.ContentType, PrintedDocument.Html, StringComparison.Ordinal))
        {
            HttpContext.Items[SecurityHeadersMiddleware.ContentSecurityPolicyItem] = PrintHtmlWriter.ContentSecurityPolicy + "; sandbox";
        }

        Response.Headers.ContentDisposition = "inline; filename=\"" + result.FileName + "\"";
        return File(result.Content.ToArray(), result.ContentType);
    }

    /// <summary>Gets a print template.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("print-templates/{id:guid}", Name = "getCustomPrintTemplate")]
    [ModuleAccess(CustomFieldRoutes.Module)]
    [ProducesResponseType<ApiResponse<PrintTemplateDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCustomPrintTemplate(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCustomPrintTemplateQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await texts.MessageAsync("loaded", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Changes a print template.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("print-templates/{id:guid}", Name = "updateCustomPrintTemplate")]
    [ModuleAccess(CustomFieldRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PrintTemplateDto>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> UpdateCustomPrintTemplate(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<UpdateCustomPrintTemplateCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await CustomPrintPayload.UpdateAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await texts.MessageAsync("template_saved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Deletes a print template.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpDelete("print-templates/{id:guid}", Name = "deleteCustomPrintTemplate")]
    [ModuleAccess(CustomFieldRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> DeleteCustomPrintTemplate(
        Guid id,
        CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCustomPrintTemplateCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, await texts.MessageAsync("template_deleted", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Makes a template the default.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("print-templates/{id:guid}/default", Name = "setDefaultCustomPrintTemplate")]
    [ModuleAccess(CustomFieldRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PrintTemplateDto>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> SetDefaultCustomPrintTemplate(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SetDefaultCustomPrintTemplateCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await texts.MessageAsync("template_default", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Copies a template.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("print-templates/{id:guid}/duplicate", Name = "duplicateCustomPrintTemplate")]
    [ModuleAccess(CustomFieldRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PrintTemplateDto>>(StatusCodes.Status201Created)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> DuplicateCustomPrintTemplate(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DuplicateCustomPrintTemplateCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await texts.MessageAsync("template_saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Exports a template, as a download with ?download=true.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("print-templates/{id:guid}/export", Name = "exportCustomPrintTemplate")]
    [ModuleAccess(CustomFieldRoutes.Module)]
    [ProducesResponseType<ApiResponse<JsonElement>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ExportCustomPrintTemplate(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ExportCustomPrintTemplateQuery(id), cancellationToken).ConfigureAwait(false);
        var download = new QueryReader(Request.Query).ReadText("download");
        return string.Equals(download, "1", StringComparison.Ordinal) || string.Equals(download, "true", StringComparison.OrdinalIgnoreCase)
            ? File(JsonSerializer.SerializeToUtf8Bytes(result.Envelope, Download), "application/json", result.FileName)
            : Ok(ApiResponse.Success(result.Envelope, await texts.MessageAsync("template_exported", cancellationToken).ConfigureAwait(false)));
    }
}
