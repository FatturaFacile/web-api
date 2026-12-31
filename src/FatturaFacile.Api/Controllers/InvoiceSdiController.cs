// <copyright file="InvoiceSdiController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Sales;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sdi.Invoices;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The electronic invoice of a sales document (Laravel "InvoiceSdiController" and "InvoiceController::generateSdiXml",
/// module "invoicing").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sales/invoices")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InvoiceSdiController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = SalesOrdersController.Module;

    /// <summary>
    /// Builds the FatturaPA file of an invoice and keeps it as a draft; an invoice SDI already has is refused (422).
    /// </summary>
    /// <param name="id">The invoice identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the file.</returns>
    [HttpPost("{id:guid}/generate-sdi-xml", Name = "sales.invoices.generate-sdi-xml")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SalesInvoiceSdiXmlDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> GenerateXml(Guid id, CancellationToken cancellationToken)
    {
        var generated = await mediator.Send(new GenerateSdiXmlCommand(id) { KeepDraft = true }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sdi.messages.generated", "FatturaPA electronic XML invoice generated successfully", cancellationToken).ConfigureAwait(false);
        var data = new SalesInvoiceSdiXmlDto(generated.InvoiceId, generated.FileName, generated.SdiStatus, generated.Xml);
        return Ok(ApiResponse.Success(data, message));
    }

    /// <summary>
    /// Sends the invoice to SDI; 422 when it cannot be sent, 502 when the channel refuses the file.
    /// </summary>
    /// <param name="id">The invoice identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>202 with the SDI state of the invoice.</returns>
    [RoleRule("invoicing.invoices.send_sdi")]
    [HttpPost("{id:guid}/send-sdi", Name = "sales.invoices.send-sdi")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InvoiceSdiMetadataDto>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> Send(Guid id, CancellationToken cancellationToken)
    {
        var metadata = await mediator.Send(new TransmitInvoiceToSdiCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sdi.messages.sent", "Invoice sent to SDI", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status202Accepted, ApiResponse.Success(metadata, message));
    }

    /// <summary>
    /// Sends up to 100 invoices to SDI; the outcome is reported per invoice.
    /// </summary>
    /// <param name="body">The "invoice_ids".</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the outcomes.</returns>
    [RoleRule("invoicing.invoices.send_sdi")]
    [HttpPost("send-sdi-bulk", Name = "sales.invoices.send-sdi-bulk")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SdiBulkResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SendBulk([FromBody] JsonElement body, [FromServices] IValidator<TransmitInvoicesToSdiCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SdiBulkPayload.ReadAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sdi.messages.bulk_sent", "SDI bulk transmission processed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Lists the transmissions and the receipts of an invoice.
    /// </summary>
    /// <param name="id">The invoice identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the logs.</returns>
    [HttpGet("{id:guid}/sdi-logs", Name = "sales.invoices.sdi-logs")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<InvoiceSdiLogsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Logs(Guid id, CancellationToken cancellationToken)
    {
        var logs = await mediator.Send(new GetInvoiceSdiLogsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sdi.messages.logs", "SDI logs retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(logs, message));
    }
}
