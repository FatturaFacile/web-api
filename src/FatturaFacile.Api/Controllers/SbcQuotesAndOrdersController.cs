// <copyright file="SbcQuotesAndOrdersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.SalesBoundedContext;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.BoundedContext.Orders;
using FatturaFacile.Application.Sales.BoundedContext.Quotes;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// CPQ quotes and framework or sales orders (Laravel "CpqQuoteAndOrderController"), module "sales_bounded_context". Every list uses the grid protocol and every record belongs to the active tenant.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sales-bounded-context")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SbcQuotesAndOrdersController(ISender mediator, ResourceMessages messages) : SbcControllerBase(mediator, messages)
{
    /// <summary>
    /// Lists the CPQ quote records of the active tenant with the grid protocol.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("quotes", Name = "sales-bounded-context.quotes.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SbcCpqQuoteDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> QuotesIndex(CancellationToken cancellationToken) =>
        ListAsync<SbcCpqQuoteDto>("sbc_quote", cancellationToken);

    /// <summary>
    /// Stores a CPQ quote with its lines ("POST /api/v1/sales-bounded-context/quotes"). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created record.</returns>
    [HttpPost("quotes", Name = "sales-bounded-context.quotes.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SbcCpqQuoteDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> QuotesStore([FromBody] JsonElement body, [FromServices] IValidator<StoreCpqQuoteCommand> validator, CancellationToken cancellationToken)
    {
        var command = await StoreCpqQuotePayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(await Mediator.Send(command, cancellationToken).ConfigureAwait(false), "sbc_quote", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Signs a quote electronically (standard, signer and certificate); the audit trail grows and the quote is accepted (404 for another tenant). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The identifier of the record.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated record.</returns>
    [HttpPost("quotes/{id:guid}/sign", Name = "sales-bounded-context.quotes.sign")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SbcCpqQuoteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> QuotesSign(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement body, [FromServices] IValidator<SignCpqQuoteCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SignCpqQuotePayload.Parse(body, id).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        return await UpdatedAsync(await Mediator.Send(command, cancellationToken).ConfigureAwait(false), "sbc_quote", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Converts a signed quote into a sales order (422 while the quote is not signed). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The identifier of the record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated record.</returns>
    [HttpPost("quotes/{id:guid}/convert-to-order", Name = "sales-bounded-context.quotes.convert-to-order")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SbcCpqQuoteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> QuotesConvertToOrder(Guid id, CancellationToken cancellationToken)
    {
        var command = new ConvertCpqQuoteToOrderCommand(id);
        return await UpdatedAsync(await Mediator.Send(command, cancellationToken).ConfigureAwait(false), "sbc_quote", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the framework or sales order records of the active tenant with the grid protocol.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("orders", Name = "sales-bounded-context.orders.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SbcFrameworkOrderDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> OrdersIndex(CancellationToken cancellationToken) =>
        ListAsync<SbcFrameworkOrderDto>("sbc_order", cancellationToken);

    /// <summary>
    /// Stores a framework agreement or a sales order (call-off) ("POST /api/v1/sales-bounded-context/orders"). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created record.</returns>
    [HttpPost("orders", Name = "sales-bounded-context.orders.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SbcFrameworkOrderDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> OrdersStore([FromBody] JsonElement body, [FromServices] IValidator<StoreFrameworkOrderCommand> validator, CancellationToken cancellationToken)
    {
        var command = await StoreFrameworkOrderPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(await Mediator.Send(command, cancellationToken).ConfigureAwait(false), "sbc_order", cancellationToken).ConfigureAwait(false);
    }
}
