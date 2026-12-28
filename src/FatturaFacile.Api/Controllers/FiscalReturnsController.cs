// <copyright file="FiscalReturnsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.FiscalRetail;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Returns, refunds and invoices of till sales.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fiscal-retail/pos")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
[ModuleAccess(FiscalRetailModule.Name)]
public sealed class FiscalReturnsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the returns, newest first.</summary>
    /// <param name="posSaleId">The sale filter.</param>
    /// <param name="posSessionId">The session filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("returns", Name = "api.v1.fiscal-retail.pos.returns.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RetailReturnDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index([FromQuery(Name = "pos_sale_id")] Guid? posSaleId, [FromQuery(Name = "pos_session_id")] Guid? posSessionId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRetailReturnsQuery(GridRequestReader.Read(Request.Query), posSaleId, posSessionId), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("fiscal_retail.returns_retrieved", "Returns retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Gets a return with its lines.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("returns/{id:guid}", Name = "api.v1.fiscal-retail.pos.returns.show")]
    [ProducesResponseType<ApiResponse<RetailReturnDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRetailReturnQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.return_retrieved", "Return retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Returns some of the goods of a sale.</summary>
    /// <param name="id">The sale.</param>
    /// <param name="body">The lines and the refund method.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("sales/{id:guid}/returns", Name = "api.v1.fiscal-retail.pos.returns.store")]
    [ModuleAccess(FiscalRetailModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RetailReturnDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Store(Guid id, [FromBody] CreateRetailReturnCommand body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return RecordedAsync(body with { PosSaleId = id }, cancellationToken);
    }

    /// <summary>Returns everything of a sale that is left.</summary>
    /// <param name="id">The sale.</param>
    /// <param name="body">The session and the refund method.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("sales/{id:guid}/refund", Name = "api.v1.fiscal-retail.pos.sales.refund")]
    [ModuleAccess(FiscalRetailModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RetailReturnDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Refund(Guid id, [FromBody] RefundRetailSaleCommand body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return RecordedAsync(body with { PosSaleId = id }, cancellationToken);
    }

    /// <summary>Invoices a till sale for a customer.</summary>
    /// <param name="id">The sale.</param>
    /// <param name="body">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("sales/{id:guid}/invoice", Name = "api.v1.fiscal-retail.pos.sales.invoice")]
    [ModuleAccess(FiscalRetailModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RetailSaleInvoiceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Invoice(Guid id, [FromBody] InvoiceRetailSaleCommand body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return InvoiceCoreAsync(id, body, cancellationToken);
    }

    private async Task<IActionResult> InvoiceCoreAsync(Guid id, InvoiceRetailSaleCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body with { PosSaleId = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.sale_invoiced", "Sale invoiced.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> RecordedAsync(IRequest<RetailReturnDto> command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.return_recorded", "Return recorded.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }
}
