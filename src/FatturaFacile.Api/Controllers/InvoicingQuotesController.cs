// <copyright file="InvoicingQuotesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CustomFields;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Invoicing;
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
/// Quotes of the invoicing module (Laravel "SalesQuoteController", "api/v1/invoicing/quotes"): the list, creation and show
/// routes and the conversion into a sales order reuse the handlers of "sales/quotes"; the internal approval (submit, approve,
/// reject) and the acceptance are specific to this module. The approval workflow engine is not ported: a submitted quote
/// always waits for an owner, admin or sales manager (approval mode "manual", no workflow instance), and the margin guardrail
/// of the pricing module is not enforced.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/invoicing/quotes")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InvoicingQuotesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the quotes ("status" filter, grid protocol, "per_page" up to 200), newest document date first.
    /// </summary>
    /// <param name="status">The exact status filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "invoicing.quotes.index")]
    [ModuleAccess(SalesOrdersController.Module)]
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
    [HttpPost("", Name = "invoicing.quotes.store")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QuoteDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveQuoteCommand> validator, CancellationToken cancellationToken)
    {
        var payload = QuotePayload.Parse(body);
        var quote = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id: null), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quote_created", "Quote created successfully", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("invoicing.quotes.show", new { id = quote.Id, version = "1" }, ApiResponse.Success(quote, message));
    }

    /// <summary>
    /// Gets a quote with its contact summary and its lines.
    /// </summary>
    /// <param name="id">The quote identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quote.</returns>
    [HttpGet("{id:guid}", Name = "invoicing.quotes.show")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<QuoteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var quote = await mediator.Send(new GetQuoteQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quote_retrieved", "Quote retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(quote, message));
    }

    /// <summary>
    /// Puts a draft quote up for internal approval (422 on "status" from any other status). The workflow engine is not
    /// ported: the approval mode is always "manual" and the workflow instance null.
    /// </summary>
    /// <param name="id">The quote identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quote, the approval mode and the workflow instance.</returns>
    [HttpPost("{id:guid}/submit-for-approval", Name = "invoicing.quotes.submit-for-approval")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QuoteApprovalSubmission>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SubmitForApproval(Guid id, CancellationToken cancellationToken)
    {
        var submission = await mediator.Send(new SubmitQuoteForApprovalCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("invoicing.messages.quote_submitted", "Quote submitted for approval", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(submission, message));
    }

    /// <summary>
    /// Approves a quote waiting for approval; allowed to owners, admins and sales managers only (403), and only from
    /// "pending_approval" (422 on "status").
    /// </summary>
    /// <param name="id">The quote identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The approved quote.</returns>
    [HttpPost("{id:guid}/approve", Name = "invoicing.quotes.approve")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QuoteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken)
    {
        var quote = await mediator.Send(new ApproveQuoteCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("invoicing.messages.quote_approved", "Quote approved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(quote, message));
    }

    /// <summary>
    /// Rejects a quote waiting for approval, with an optional reason appended to its notes; allowed to owners, admins and
    /// sales managers only (403), and only from "pending_approval" (422 on "status").
    /// </summary>
    /// <param name="id">The quote identifier.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="body">The optional reason (at most 1000 characters).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rejected quote.</returns>
    [HttpPost("{id:guid}/reject", Name = "invoicing.quotes.reject")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QuoteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(
        Guid id,
        [FromServices] IValidator<RejectQuoteCommand> validator,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body = null,
        CancellationToken cancellationToken = default)
    {
        var payload = QuoteRejectionPayload.Parse(JsonBody.OrEmpty(body));
        var quote = await mediator.Send(await payload.EnsureTypesAsync(id, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("invoicing.messages.quote_rejected", "Quote rejected", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(quote, message));
    }

    /// <summary>
    /// Accepts a quote on behalf of the customer: the status machine must allow it and the quote must be within its
    /// validity (422); the signature time is set when absent.
    /// </summary>
    /// <param name="id">The quote identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accepted quote.</returns>
    [HttpPost("{id:guid}/accept", Name = "invoicing.quotes.accept")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QuoteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Accept(Guid id, CancellationToken cancellationToken)
    {
        var quote = await mediator.Send(new AcceptQuoteCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("invoicing.messages.quote_accepted", "Quote accepted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(quote, message));
    }

    /// <summary>
    /// Converts a quote into a confirmed sales order (the same conversion as "sales/quotes/{id}/convert-to-order").
    /// </summary>
    /// <param name="id">The quote identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created sales order.</returns>
    [HttpPost("{id:guid}/convert", Name = "invoicing.quotes.convert")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JsonElement>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ConvertToOrder(Guid id, CancellationToken cancellationToken)
    {
        var outcome = await mediator.Send(new ConvertQuoteToOrderCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.quote_to_order", "Quote converted to order", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(outcome.Document, message));
    }
}
