// <copyright file="PublicApiController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Asp.Versioning;
using FatturaFacile.Api.Integrations;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Integrations.PublicApi;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Integrations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The public REST API for external systems, authenticated with an API key that fixes the tenant: reads, and the
/// creation of drafts only.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(IntegrationsRoutes.PublicRoot)]
[Produces("application/json")]
[AllowAnonymous]
public sealed class PublicApiController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>A page of sales documents, newest first.</summary>
    /// <param name="status">draft, posted or cancelled.</param>
    /// <param name="invoiceType">standard, credit_note or proforma.</param>
    /// <param name="paymentStatus">unpaid, partial or paid.</param>
    /// <param name="clientId">The customer.</param>
    /// <param name="number">A part of the number.</param>
    /// <param name="dateFrom">The first day.</param>
    /// <param name="dateTo">The last day.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of documents.</returns>
    [HttpGet("invoices", Name = "public.invoices.index")]
    [RequireApiKeyScope(ApiKeyScopes.InvoicesRead)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PublicInvoiceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The bound query of the list.")]
    public async Task<IActionResult> Invoices(
        [FromQuery] string? status,
        [FromQuery(Name = "invoice_type")] string? invoiceType,
        [FromQuery(Name = "payment_status")] string? paymentStatus,
        [FromQuery(Name = "client_id")] Guid? clientId,
        [FromQuery] string? number,
        [FromQuery(Name = "date_from")] DateOnly? dateFrom,
        [FromQuery(Name = "date_to")] DateOnly? dateTo,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken)
    {
        var query = new ListPublicInvoicesQuery(status, invoiceType, paymentStatus, clientId, number, dateFrom, dateTo, page, perPage);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("integrations.messages.invoices_listed", "Invoices loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result, message));
    }

    /// <summary>One sales document with lines, instalments and SDI status.</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document found.</returns>
    [HttpGet("invoices/{id:guid}", Name = "public.invoices.show")]
    [RequireApiKeyScope(ApiKeyScopes.InvoicesRead)]
    [ProducesResponseType<ApiResponse<PublicInvoiceDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Invoice(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPublicInvoiceQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("integrations.messages.invoice_loaded", "Invoice loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates a draft invoice or a proforma; nothing is issued or sent to SDI.</summary>
    /// <param name="command">The draft.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created draft.</returns>
    [HttpPost("invoices", Name = "public.invoices.store")]
    [RequireApiKeyScope(ApiKeyScopes.InvoicesWrite)]
    [ProducesResponseType<ApiResponse<PublicInvoiceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = "Authenticated by an API key header only: no ambient credential.")]
    public async Task<IActionResult> CreateInvoice([FromBody] CreatePublicInvoiceCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("integrations.messages.draft_created", "Draft created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>A page of customers.</summary>
    /// <param name="search">Name, e-mail, VAT number or fiscal code.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of customers found.</returns>
    [HttpGet("clients", Name = "public.clients.index")]
    [RequireApiKeyScope(ApiKeyScopes.ClientsRead)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PublicClientDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Clients(
        [FromQuery] string? search,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPublicClientsQuery(search, page, perPage), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("integrations.messages.clients_listed", "Clients loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result, message));
    }

    /// <summary>The unpaid F24 forms due soon, with the total to pay in the metadata.</summary>
    /// <param name="daysAhead">The days ahead, 1 to 365.</param>
    /// <param name="includeOverdue">true, false, 1 or 0.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The deadlines.</returns>
    /// <exception cref="RequestValidationException">The include overdue flag is not a boolean.</exception>
    [HttpGet("f24/deadlines", Name = "public.f24.deadlines")]
    [RequireApiKeyScope(ApiKeyScopes.F24Read)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PublicF24DeadlineDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> F24Deadlines(
        [FromQuery(Name = "days_ahead")] int? daysAhead,
        [FromQuery(Name = "include_overdue")] string? includeOverdue,
        CancellationToken cancellationToken)
    {
        bool? overdue = includeOverdue?.ToUpperInvariant() switch
        {
            null or "" => null,
            "1" or "TRUE" => true,
            "0" or "FALSE" => false,
            _ => throw RequestValidationException.ForField("include_overdue", "The include overdue field must be true or false."),
        };
        var result = await mediator.Send(new ListPublicF24DeadlinesQuery(daysAhead, overdue), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("integrations.messages.deadlines_listed", "F24 deadlines loaded.", cancellationToken).ConfigureAwait(false);
        var total = result.Sum(d => d.TotalPayable).ToString("F2", CultureInfo.InvariantCulture);
        return Ok(ApiResponse.Success(result, message, new Dictionary<string, object?>(StringComparer.Ordinal) { ["total_payable"] = total }));
    }
}
