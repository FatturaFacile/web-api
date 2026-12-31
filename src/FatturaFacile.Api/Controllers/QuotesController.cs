// <copyright file="QuotesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CustomFields;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Sales;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Sales quotes of the active tenant (Laravel "QuoteController" and "QuoteRevisionController", module "invoicing"):
/// numbered on the gapless quote series, with lines and totals, revisions, expiry, customer signature and conversion
/// into a sales order, a delivery note or an invoice.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sales/quotes")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class QuotesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module guarding the quotes.
    /// </summary>
    public const string Module = "invoicing";

    /// <summary>
    /// Lists the quotes ("status" filter, grid protocol, "per_page" up to 200), newest document date first.
    /// </summary>
    /// <param name="status">The exact status filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "sales.quotes.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<QuoteDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index([FromQuery] string? status, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListQuotesQuery(GridRequestReader.Read(Request.Query), status, CustomFieldQueryReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("sales.messages.quotes_list", "Quotes retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates a quote with its lines. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The quote fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created quote.</returns>
    [HttpPost("", Name = "sales.quotes.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QuoteDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveQuoteCommand> validator, CancellationToken cancellationToken)
    {
        var payload = QuotePayload.Parse(body);
        var quote = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id: null), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quote_created", "Quote created successfully", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("sales.quotes.show", new { id = quote.Id, version = "1" }, ApiResponse.Success(quote, message));
    }

    /// <summary>
    /// Moves the open quotes past their validity date to expired.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of expired quotes.</returns>
    [HttpPost("expire", Name = "sales.quotes.expire")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExpireQuotesResult>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Expire(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ExpireQuotesCommand(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quotes_expired", "Quotes past their validity date expired", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Gets a quote with its contact summary and its lines.
    /// </summary>
    /// <param name="id">The quote identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quote.</returns>
    [HttpGet("{id:guid}", Name = "sales.quotes.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<QuoteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var quote = await mediator.Send(new GetQuoteQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quote_retrieved", "Quote retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(quote, message));
    }

    /// <summary>
    /// Updates the supplied fields of a quote; supplied lines replace the stored ones and the totals are recomputed.
    /// </summary>
    /// <param name="id">The quote identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated quote.</returns>
    [HttpPut("{id:guid}", Name = "sales.quotes.update")]
    [HttpPatch("{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QuoteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveQuoteCommand> validator, CancellationToken cancellationToken)
    {
        var payload = QuotePayload.Parse(body);
        var quote = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quote_updated", "Quote updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(quote, message));
    }

    /// <summary>
    /// Deletes a quote; accepted and invoiced quotes cannot be deleted.
    /// </summary>
    /// <param name="id">The quote identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{id:guid}", Name = "sales.quotes.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteQuoteCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quote_deleted", "Quote deleted successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Converts a quote into a confirmed sales order.
    /// </summary>
    /// <param name="id">The quote identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created sales order.</returns>
    [HttpPost("{id:guid}/convert-to-order", Name = "sales.quotes.convert-to-order")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JsonElement>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ConvertToOrder(Guid id, CancellationToken cancellationToken)
    {
        var outcome = await mediator.Send(new ConvertQuoteToOrderCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quote_to_order", "Quote converted to order", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(outcome.Document, message));
    }

    /// <summary>
    /// Ships a quote straight away: creates and issues a delivery note with every line of the quote.
    /// </summary>
    /// <param name="id">The quote identifier.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="body">The transport data (optional).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created delivery note.</returns>
    [HttpPost("{id:guid}/delivery-note", Name = "sales.quotes.delivery-note")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JsonElement>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreateDeliveryNote(
        Guid id,
        [FromServices] IValidator<ConvertQuoteToDeliveryNoteCommand> validator,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement body = default,
        CancellationToken cancellationToken = default)
    {
        var payload = QuoteDeliveryNotePayload.Parse(body);
        var outcome = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quote_delivery_note", "Delivery note created from quote", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(outcome.Document, message));
    }

    /// <summary>
    /// Invoices a quote directly.
    /// </summary>
    /// <param name="id">The quote identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created invoice.</returns>
    [HttpPost("{id:guid}/invoice", Name = "sales.quotes.invoice")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JsonElement>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreateInvoice(Guid id, CancellationToken cancellationToken)
    {
        var outcome = await mediator.Send(new ConvertQuoteToInvoiceCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quote_invoiced", "Invoice created from quote", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(outcome.Document, message));
    }

    /// <summary>
    /// Creates the next revision of an open quote and supersedes it.
    /// </summary>
    /// <param name="id">The quote identifier.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="body">The changes of the revision (optional).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new quote.</returns>
    [HttpPost("{id:guid}/revise", Name = "sales.quotes.revise")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QuoteDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Revise(
        Guid id,
        [FromServices] IValidator<ReviseQuoteCommand> validator,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement body = default,
        CancellationToken cancellationToken = default)
    {
        var payload = QuoteRevisionPayload.Parse(body);
        var revision = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quote_revised", "Quote revision created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(revision, message));
    }

    /// <summary>
    /// Stores the signature of the customer and accepts the quote; a quote can be signed only once.
    /// </summary>
    /// <param name="id">The quote identifier.</param>
    /// <param name="body">The signer and the signature image.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The signed quote.</returns>
    [HttpPost("{id:guid}/signature", Name = "sales.quotes.signature")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QuoteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Sign(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SignQuoteCommand> validator, CancellationToken cancellationToken)
    {
        var payload = QuoteSignaturePayload.Parse(body);
        var quote = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quote_signed", "Quote signed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(quote, message));
    }
}
