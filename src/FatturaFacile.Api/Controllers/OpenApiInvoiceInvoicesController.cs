// <copyright file="OpenApiInvoiceInvoicesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.OpenApiInvoice;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.OpenApiInvoice;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>The electronic invoices.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(OaiRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class OpenApiInvoiceInvoicesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the invoices.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page.</returns>
    [HttpGet("invoices", Name = "openapi-invoice.invoices.index")]
    [ModuleAccess(OaiRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<OaiInvoiceDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new ListOaiInvoicesQuery(
            GridRequestReader.Read(Request.Query),
            query.ReadText("country"),
            query.ReadText("direction"),
            query.ReadText("state"),
            query.ReadText("fiscal_id"),
            query.ReadText("document_number"),
            query.ReadDate("issue_from"),
            query.ReadDate("issue_to"));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("openapi_invoice.messages.listed", "Loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Shows an invoice with its timeline.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invoice.</returns>
    [HttpGet("invoices/{id:guid}", Name = "openapi-invoice.invoices.show")]
    [ModuleAccess(OaiRoutes.Module)]
    [ProducesResponseType<ApiResponse<OaiInvoiceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await mediator.Send(new GetOaiInvoiceQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.loaded", "Loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(invoice, message));
    }

    /// <summary>Lists the status timeline of an invoice.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entries.</returns>
    [HttpGet("invoices/{id:guid}/timeline", Name = "openapi-invoice.invoices.timeline")]
    [ModuleAccess(OaiRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<OaiInvoiceEventDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Timeline(Guid id, CancellationToken cancellationToken)
    {
        var entries = await mediator.Send(new GetOaiInvoiceTimelineQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.listed", "Loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(entries, message));
    }

    /// <summary>Mirrors the remote invoices of a country.</summary>
    /// <param name="body">The optional filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    [HttpPost("invoices/sync", Name = "openapi-invoice.invoices.sync")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OaiMirrorResultDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Sync([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] OaiInvoiceSyncBody? body, CancellationToken cancellationToken)
    {
        var command = new SyncOaiInvoicesCommand(body?.Country, body?.FiscalId, body?.State, body?.Direction);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.synced", "Synchronised.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Validates a FatturaPA XML without sending it.</summary>
    /// <param name="body">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    [HttpPost("invoices/validate", Name = "openapi-invoice.invoices.validate")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OaiInvoiceXmlCheckDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Validate([FromBody] OaiInvoiceXmlBody body, CancellationToken cancellationToken)
    {
        var check = await mediator.Send(new ValidateOaiInvoiceXmlCommand(body?.Xml), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(
            check.Valid ? "openapi_invoice.messages.xml_valid" : "openapi_invoice.messages.xml_invalid",
            check.Valid ? "The XML is valid." : "The XML was refused.",
            cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(check, message));
    }

    /// <summary>Transmits a FatturaPA XML to the SDI.</summary>
    /// <param name="body">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>202 with the queued invoice, or 201 with the transmitted one.</returns>
    [HttpPost("invoices/italian", Name = "openapi-invoice.invoices.italian")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OaiInvoiceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse<OaiInvoiceDto>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SendItalian([FromBody] OaiInvoiceXmlBody body, CancellationToken cancellationToken)
    {
        var command = new SendOaiItalianInvoiceCommand(body?.Xml, body?.LocalInvoiceId, body?.SendNow, body?.SignatureUser, body?.SignaturePassword);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return result.Queued
            ? await QueuedAsync(result.Invoice, cancellationToken).ConfigureAwait(false)
            : StatusCode(
                StatusCodes.Status201Created,
                ApiResponse.Success(result.Invoice, await messages.TranslateAsync("openapi_invoice.messages.invoice_sent", "Invoice transmitted.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Queues an invoice for the FR, DE, BE or worldwide endpoint.</summary>
    /// <param name="country">FR, DE, BE or WW.</param>
    /// <param name="body">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>202 with the queued invoice.</returns>
    [HttpPost("invoices/{country:regex(^(FR|DE|BE|WW)$)}/send", Name = "openapi-invoice.invoices.send")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OaiInvoiceDto>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> SendForeign(string country, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(country);
        return SendForeignCoreAsync(country, body, cancellationToken);
    }

    private async Task<IActionResult> SendForeignCoreAsync(string country, JsonElement body, CancellationToken cancellationToken)
    {
        var command = new SendOaiForeignInvoiceCommand(country.ToUpperInvariant(), OaiRoutes.Body(body));
        var invoice = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await QueuedAsync(invoice, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> QueuedAsync(OaiInvoiceDto invoice, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync("openapi_invoice.messages.invoice_queued", "Invoice queued.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status202Accepted, ApiResponse.Success(invoice, message));
    }
}
