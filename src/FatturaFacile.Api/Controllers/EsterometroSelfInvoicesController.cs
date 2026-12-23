// <copyright file="EsterometroSelfInvoicesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Esterometro;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.PagoPaEbillHub;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Esterometro;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The self-invoices of the esterometro module (Laravel "SelfInvoiceController", module "esterometro").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/esterometro")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class EsterometroSelfInvoicesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module of the esterometro.</summary>
    public const string Module = "esterometro";

    /// <summary>Previews the classification of a supplier invoice without storing anything.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("classify-preview", Name = "esterometro.classify-preview")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ClassificationResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ClassifyPreview([FromBody] JsonElement body, [FromServices] IValidator<ClassifyPreviewQuery> validator, CancellationToken cancellationToken)
    {
        var query = await EsterometroPayload.ClassifyAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("esterometro.message.classification_previewed", "Classification previewed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the self-invoices, newest first; "search" matches the number, the supplier and the original invoice.</summary>
    /// <param name="search">The text to look for.</param>
    /// <param name="includeXml">Whether the rows carry the file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("self-invoices", Name = "esterometro.self-invoices.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SelfInvoiceDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index([FromQuery] string? search, [FromQuery(Name = "include_xml")] string? includeXml, CancellationToken cancellationToken)
    {
        var query = new ListSelfInvoicesQuery(GridRequestReader.Read(Request.Query), search, QueryFlags.Parse(includeXml) ?? false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "esterometro.message.self_invoices_listed", "Self-invoices retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a self-invoice from manual input, with its lines and the file of the draft.</summary>
    /// <param name="includeXml">Whether the response carries the file.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("self-invoices", Name = "esterometro.self-invoices.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SelfInvoiceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromQuery(Name = "include_xml")] string? includeXml, [FromBody] JsonElement body, [FromServices] IValidator<CreateSelfInvoiceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await EsterometroPayload.CreateAsync(QueryFlags.Parse(includeXml) ?? false, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("esterometro.message.self_invoice_created", "Self-invoice created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Sends up to 50 self-invoices to the exchange system; a failure of one does not stop the others.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("self-invoices/batch-send", Name = "esterometro.self-invoices.batch-send")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BatchSendResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> BatchSend([FromBody] JsonElement body, [FromServices] IValidator<BatchSendSelfInvoicesCommand> validator, CancellationToken cancellationToken)
    {
        var command = await EsterometroPayload.BatchSendAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("esterometro.message.batch_sent", "Batch send completed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Shows a self-invoice with its file, its lines and its history.</summary>
    /// <param name="id">The self-invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("self-invoices/{id:guid}", Name = "esterometro.self-invoices.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SelfInvoiceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetSelfInvoiceQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("esterometro.message.self_invoice_retrieved", "Self-invoice retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes the master data of a self-invoice that was not handed to SDI and rebuilds its file.</summary>
    /// <param name="id">The self-invoice.</param>
    /// <param name="includeXml">Whether the response carries the file.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("self-invoices/{id:guid}", Name = "esterometro.self-invoices.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SelfInvoiceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromQuery(Name = "include_xml")] string? includeXml, [FromBody] JsonElement body, [FromServices] IValidator<UpdateSelfInvoiceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await EsterometroPayload.UpdateAsync(id, QueryFlags.Parse(includeXml) ?? false, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("esterometro.message.self_invoice_updated", "Self-invoice updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Posts a validated self-invoice to the VAT registers and the ledger.</summary>
    /// <param name="id">The self-invoice.</param>
    /// <param name="includeXml">Whether the response carries the file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("self-invoices/{id:guid}/reconcile-vat", Name = "esterometro.self-invoices.reconcile-vat")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SelfInvoiceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ReconcileVat(Guid id, [FromQuery(Name = "include_xml")] string? includeXml, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ReconcileSelfInvoiceVatCommand(id, QueryFlags.Parse(includeXml) ?? false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("esterometro.message.vat_reconciled", "VAT registers reconciled.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Records a receipt of SDI about a self-invoice.</summary>
    /// <param name="id">The self-invoice.</param>
    /// <param name="includeXml">Whether the response carries the file.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("self-invoices/{id:guid}/sdi-notification", Name = "esterometro.self-invoices.sdi-notification")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SelfInvoiceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RecordSdiNotification(Guid id, [FromQuery(Name = "include_xml")] string? includeXml, [FromBody] JsonElement body, [FromServices] IValidator<RecordSdiNotificationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await EsterometroPayload.NotificationAsync(id, QueryFlags.Parse(includeXml) ?? false, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("esterometro.message.sdi_notification_recorded", "SDI notification recorded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Sends one self-invoice to SDI.</summary>
    /// <param name="id">The self-invoice.</param>
    /// <param name="includeXml">Whether the response carries the file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("self-invoices/{id:guid}/send-sdi", Name = "esterometro.self-invoices.send-sdi")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SelfInvoiceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> SendToSdi(Guid id, [FromQuery(Name = "include_xml")] string? includeXml, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SendSelfInvoiceCommand(id, QueryFlags.Parse(includeXml) ?? false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("esterometro.message.sent_to_sdi", "Self-invoice sent to SDI.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Builds and validates the file of a self-invoice and, unless told otherwise, posts the VAT registers.</summary>
    /// <param name="id">The self-invoice.</param>
    /// <param name="reconcileVat">Whether to post the VAT registers (default true).</param>
    /// <param name="includeXml">Whether the response carries the file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("self-invoices/{id:guid}/validate", Name = "esterometro.self-invoices.validate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SelfInvoiceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Validate(Guid id, [FromQuery(Name = "reconcile_vat")] string? reconcileVat, [FromQuery(Name = "include_xml")] string? includeXml, CancellationToken cancellationToken)
    {
        var command = new ValidateSelfInvoiceCommand(id, QueryFlags.Parse(reconcileVat) ?? true, QueryFlags.Parse(includeXml) ?? false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("esterometro.message.self_invoice_validated", "Self-invoice validated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads the FatturaPA file of a self-invoice.</summary>
    /// <param name="id">The self-invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("self-invoices/{id:guid}/xml", Name = "esterometro.self-invoices.xml")]
    [ModuleAccess(Module)]
    [Produces("application/xml")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DownloadXml(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetSelfInvoiceXmlQuery(id), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), "application/xml", file.FileName);
    }

    /// <summary>Generates a self-invoice from a supplier invoice, classified by the rules.</summary>
    /// <param name="passiveInvoiceId">The supplier invoice.</param>
    /// <param name="includeXml">Whether the response carries the file.</param>
    /// <param name="body">The optional request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("self-invoices/from-passive/{passiveInvoiceId:guid}", Name = "esterometro.self-invoices.from-passive")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SelfInvoiceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> FromPassive(Guid passiveInvoiceId, [FromQuery(Name = "include_xml")] string? includeXml, [FromBody] JsonElement? body, [FromServices] IValidator<GenerateSelfInvoiceFromPassiveCommand> validator, CancellationToken cancellationToken)
    {
        var command = await EsterometroPayload.FromPassiveAsync(passiveInvoiceId, QueryFlags.Parse(includeXml) ?? false, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("esterometro.message.self_invoice_generated", "Self-invoice generated.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}
