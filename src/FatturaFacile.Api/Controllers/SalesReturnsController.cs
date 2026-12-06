// <copyright file="SalesReturnsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Sales;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.Returns;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Sales returns, the reverse logistics of the sales cycle (Laravel "SalesReturnController", module "invoicing"): a return
/// refers to the delivery note or the invoice the goods came with, is authorised or refused by a sales manager, received in
/// the warehouse and finally credited with a credit note on the original invoice.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sales/returns")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SalesReturnsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the returns ("status" and "contact_id" filters, grid protocol), newest document date first.
    /// </summary>
    /// <param name="status">The exact status filter.</param>
    /// <param name="contactId">Restricts the returns to a customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "sales.returns.index")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SalesReturnDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index([FromQuery] string? status, [FromQuery(Name = "contact_id")] string? contactId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListSalesReturnsQuery(GridRequestReader.Read(Request.Query), status, QueryGuids.Read(contactId)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("sales.messages.returns_list", "Returns retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Records a return request. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The return fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created return.</returns>
    [HttpPost("", Name = "sales.returns.store")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SalesReturnDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateSalesReturnCommand> validator, CancellationToken cancellationToken)
    {
        var payload = SalesReturnPayload.Parse(body);
        var created = await mediator.Send(await payload.EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.return_created", "Return requested", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("sales.returns.show", new { id = created.Id, version = "1" }, ApiResponse.Success(created, message));
    }

    /// <summary>
    /// Gets a return with its customer and its lines.
    /// </summary>
    /// <param name="id">The return identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return.</returns>
    [HttpGet("{id:guid}", Name = "sales.returns.show")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<SalesReturnDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var salesReturn = await mediator.Send(new GetSalesReturnQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.return_retrieved", "Return retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(salesReturn, message));
    }

    /// <summary>
    /// Authorises a requested return (sales managers only).
    /// </summary>
    /// <param name="id">The return identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The approved return.</returns>
    [HttpPost("{id:guid}/approve", Name = "sales.returns.approve")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SalesReturnDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken)
    {
        var salesReturn = await mediator.Send(new ApproveSalesReturnCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.return_approved", "Return approved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(salesReturn, message));
    }

    /// <summary>
    /// Refuses a requested return with the reason told to the customer (sales managers only).
    /// </summary>
    /// <param name="id">The return identifier.</param>
    /// <param name="body">The reason.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rejected return.</returns>
    [HttpPost("{id:guid}/reject", Name = "sales.returns.reject")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SalesReturnDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RejectSalesReturnCommand> validator, CancellationToken cancellationToken)
    {
        var payload = SalesReturnRejectionPayload.Parse(body);
        var salesReturn = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.return_rejected", "Return rejected", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(salesReturn, message));
    }

    /// <summary>
    /// Cancels a return that was not received yet.
    /// </summary>
    /// <param name="id">The return identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cancelled return.</returns>
    [HttpPost("{id:guid}/cancel", Name = "sales.returns.cancel")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SalesReturnDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var salesReturn = await mediator.Send(new CancelSalesReturnCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.return_cancelled", "Return cancelled", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(salesReturn, message));
    }

    /// <summary>
    /// Receives an authorised return: every line in full, or the quantities, conditions and restock flags of the lines sent.
    /// </summary>
    /// <param name="id">The return identifier.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="body">The optional receipt details.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The received return.</returns>
    [HttpPost("{id:guid}/receive", Name = "sales.returns.receive")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SalesReturnDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Receive(
        Guid id,
        [FromServices] IValidator<ReceiveSalesReturnCommand> validator,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement body = default,
        CancellationToken cancellationToken = default)
    {
        var payload = SalesReturnReceiptPayload.Parse(body);
        var salesReturn = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.return_received", "Return received", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(salesReturn, message));
    }

    /// <summary>
    /// Credits a received return with one credit note on the original invoice, for the received quantities at the price they
    /// were sold.
    /// </summary>
    /// <param name="id">The return identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The credited return.</returns>
    [HttpPost("{id:guid}/credit-note", Name = "sales.returns.credit-note")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SalesReturnDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Credit(Guid id, CancellationToken cancellationToken)
    {
        var salesReturn = await mediator.Send(new CreditSalesReturnCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.return_credited", "Return credited", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(salesReturn, message));
    }
}
