// <copyright file="PassiveInvoicesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Purchases;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Purchases.PassiveInvoices;
using FatturaFacile.Application.Purchases.SupplierInvoices;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Received (passive) invoices (Laravel "PassiveInvoiceController" and "PurchasesController", module "procurement"): the
/// list, the FatturaPA upload, the Swiss QR-bill scan and the self-invoice that regularizes a received document. The SDI
/// envelope record, the ledger posting and the sensitive-access audit of the list are not ported.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/purchases/passive-invoices")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PassiveInvoicesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The value of the "Link" header that points the deprecated SDI import to its successor.
    /// </summary>
    public const string SuccessorLink = "</api/v1/purchases/passive-invoices/receive-xml>; rel=\"successor-version\"";

    /// <summary>
    /// Lists the received documents (grid protocol, "per_page" up to 200), newest document date first.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "purchases.passive-invoices.index")]
    [ModuleAccess(PurchaseOrdersController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PassiveInvoiceDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListSupplierInvoicesQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("purchases.messages.passive_invoices_list", "Received invoices retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Imports a FatturaPA file ("xml_file", an ".xml" or ".txt" file of at most 10 MB). Deprecated: use "receive-xml".
    /// Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="xmlFile">The FatturaPA file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The summary of the import: 201 when a document was registered, 200 when all were already received.</returns>
    [HttpPost("import-sdi", Name = "purchases.passive-invoices.import-sdi")]
    [ModuleAccess(PurchaseOrdersController.Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<ImportedSdiInvoiceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse<ImportedSdiInvoiceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> ImportSdi([FromForm(Name = "xml_file")] IFormFile? xmlFile, CancellationToken cancellationToken)
    {
        var content = await UploadedFileReader.ReadAsync(xmlFile, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(new ImportSdiPassiveInvoiceCommand(xmlFile?.FileName, content), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("purchases.messages.sdi_imported", "Supplier invoices imported successfully", cancellationToken).ConfigureAwait(false);
        Response.Headers["X-Deprecated"] = "true";
        Response.Headers.Link = SuccessorLink;
        return StatusCode(result.Created ? StatusCodes.Status201Created : StatusCodes.Status200OK, ApiResponse.Success(result.Summary, message));
    }

    /// <summary>
    /// Receives a FatturaPA file ("file", an ".xml", ".p7m" or ".txt" file of at most 10 MB): its documents are registered, the
    /// ones already received are returned as duplicates. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="file">The FatturaPA file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>One entry per document of the file.</returns>
    [HttpPost("receive-xml", Name = "purchases.passive-invoices.receive-xml")]
    [ModuleAccess(PurchaseOrdersController.Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ReceivedPassiveInvoiceDto>>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ReceiveXml(IFormFile? file, CancellationToken cancellationToken)
    {
        var content = await UploadedFileReader.ReadAsync(file, cancellationToken).ConfigureAwait(false);
        var received = await mediator.Send(new ReceivePassiveInvoiceCommand(file?.FileName, content), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("purchases.messages.invoices_received", "Supplier invoices received", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(received, message));
    }

    /// <summary>
    /// Records a Swiss QR-bill from its decoded text payload as a received document. Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="body">The QR payload, the tax total and the exchange rate.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The scan: 201 when the bill was recorded now, 200 when it had been recorded before.</returns>
    [HttpPost("scan-qr-bill", Name = "purchases.passive-invoices.scan-qr-bill")]
    [ModuleAccess(PurchaseOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QrBillScanDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse<QrBillScanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ScanQrBill([FromBody] JsonElement body, [FromServices] IValidator<ScanQrBillCommand> validator, CancellationToken cancellationToken)
    {
        var payload = ScanQrBillPayload.Parse(body);
        var result = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("purchases.messages.qr_bill_scanned", "QR-bill scanned successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(result.Created ? StatusCodes.Status201Created : StatusCodes.Status200OK, ApiResponse.Success(result.Scan, message));
    }

    /// <summary>
    /// Issues the self-invoice (reverse charge, TD16 to TD19, or TD28) that regularizes a received document. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The received document identifier.</param>
    /// <param name="body">The document type, date, tax rate, VAT nature, description and notes.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The issued invoice.</returns>
    [HttpPost("{id:guid}/self-invoice", Name = "purchases.passive-invoices.self-invoice")]
    [ModuleAccess(PurchaseOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InvoiceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SelfInvoice(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreateSelfInvoiceCommand> validator, CancellationToken cancellationToken)
    {
        var payload = SelfInvoicePayload.Parse(body);
        var invoice = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("purchases.messages.self_invoice_created", "Self-invoice created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(invoice, message));
    }
}
