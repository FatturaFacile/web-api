// <copyright file="SdiController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Sdi;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Application.Sdi.Integration;
using FatturaFacile.Application.Sdi.Invoices;
using FatturaFacile.Application.Sdi.Passive;
using FatturaFacile.Application.Sdi.Transmissions;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The SDI operations on sales and supplier invoices (Laravel "SdiController", modules "invoicing" and "procurement").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sdi")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SdiController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = SalesOrdersController.Module;

    /// <summary>
    /// Builds and checks the file of an invoice without saving anything.
    /// </summary>
    /// <param name="id">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the outcome of the checks.</returns>
    [HttpPost("invoices/{id:guid}/preflight", Name = "sdi.invoices.preflight")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SdiPreflightDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preflight(Guid id, CancellationToken cancellationToken)
    {
        var outcome = await mediator.Send(new PreflightSdiInvoiceQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sdi.messages.preflight_completed", "Pre-flight completed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(outcome, message));
    }

    /// <summary>
    /// Generates, validates and stores the file of an invoice.
    /// </summary>
    /// <param name="id">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the generated file data.</returns>
    [HttpPost("invoices/{id:guid}/generate-xml", Name = "sdi.invoices.generate-xml")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GeneratedSdiXmlDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> GenerateXml(Guid id, CancellationToken cancellationToken)
    {
        var generated = await mediator.Send(new GenerateSdiXmlCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sdi.messages.generated", "FatturaPA file generated and validated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(generated, message));
    }

    /// <summary>
    /// Downloads the file of an invoice.
    /// </summary>
    /// <param name="id">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the XML attachment.</returns>
    [HttpGet("invoices/{id:guid}/download-xml", Name = "sdi.invoices.download-xml")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DownloadXml(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadSdiXmlQuery(id), cancellationToken).ConfigureAwait(false);
        return File(Encoding.UTF8.GetBytes(file.Xml), "application/xml; charset=UTF-8", file.FileName);
    }

    /// <summary>
    /// Renders the file of an invoice as HTML.
    /// </summary>
    /// <param name="id">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the HTML page.</returns>
    [HttpGet("invoices/{id:guid}/preview-html", Name = "sdi.invoices.preview-html")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PreviewHtml(Guid id, CancellationToken cancellationToken)
    {
        var html = await mediator.Send(new PreviewSdiHtmlQuery(id), cancellationToken).ConfigureAwait(false);
        return SdiHtmlResponse.Create(HttpContext, html);
    }

    /// <summary>
    /// Lists the transmissions of sales invoices.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the page.</returns>
    [HttpGet("transmissions", Name = "sdi.transmissions.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SdiTransmissionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Transmissions(CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var query = new ListSdiTransmissionsQuery(reader.ReadString("status"), reader.ReadString("search"), reader.ReadInt("page"), reader.ReadInt("per_page"));
        reader.ThrowIfInvalid();
        var page = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sdi.messages.transmissions_list", "SDI transmissions retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(page, message));
    }

    /// <summary>
    /// Issues the integration self-invoice (TD16 to TD19) of a supplier invoice.
    /// </summary>
    /// <param name="invoice">The received document.</param>
    /// <param name="body">The options of the self-invoice.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the self-invoice.</returns>
    [HttpPost("supplier-invoices/{invoice:guid}/generate-integration", Name = "sdi.supplier-invoices.generate-integration")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InvoiceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> GenerateIntegration(Guid invoice, [FromBody] JsonElement body, [FromServices] IValidator<GenerateSupplierIntegrationCommand> validator, CancellationToken cancellationToken)
    {
        var payload = SupplierIntegrationPayload.Parse(body);
        var command = await payload.EnsureTypesAsync(payload.ToCommand(invoice), validator, cancellationToken).ConfigureAwait(false);
        var created = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sdi.messages.self_invoice_created", "Self-invoice issued", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(created, message));
    }

    /// <summary>
    /// Reads a supplier file, plain or signed: previews it, or receives its invoices.
    /// </summary>
    /// <param name="file">The ".xml" or ".xml.p7m" file.</param>
    /// <param name="form">The multipart fields; "preview_only" asks for a preview without saving.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 for a preview, 201 when the invoices were received.</returns>
    [HttpPost("passive/import", Name = "sdi.passive.import")]
    [ModuleAccess(PurchaseOrdersController.Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<SdiPassiveImportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<SdiPassiveImportDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ImportPassive(IFormFile? file, IFormCollection form, CancellationToken cancellationToken)
    {
        var content = await UploadedBytesReader.ReadAsync(file, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(new ImportSdiPassiveFileCommand(file?.FileName, content, SdiPassiveImportFields.PreviewOnly(form)), cancellationToken).ConfigureAwait(false);
        var preview = result.Invoices is null;
        var message = preview
            ? await messages.TranslateAsync("sdi.messages.preview_ready", "File preview ready", cancellationToken).ConfigureAwait(false)
            : await messages.TranslateAsync("purchases.messages.invoices_received", "Supplier invoices received", cancellationToken).ConfigureAwait(false);
        return StatusCode(preview ? StatusCodes.Status200OK : StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }
}
