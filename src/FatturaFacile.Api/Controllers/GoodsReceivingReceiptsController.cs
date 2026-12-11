// <copyright file="GoodsReceivingReceiptsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.GoodsReceiving;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.GoodsReceiving.Receipts;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The goods receipts (entrata merci) against a purchase order, module "procurement" (Laravel "GoodsReceiptController" index,
/// store and show). A receipt is a draft until it is posted; the other receipt actions follow in the next slice.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/goods-receipts")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class GoodsReceivingReceiptsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the goods receipts as a grid page, latest arrival first.</summary>
    /// <param name="filters">The optional filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of receipts, or the distinct values of a column.</returns>
    [HttpGet("", Name = "goods-receiving.index")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<GoodsReceiptDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public Task<IActionResult> Index([FromQuery] GoodsReceiptFilterQuery filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return ListAsync(filters, cancellationToken);
    }

    /// <summary>
    /// Creates a goods receipt draft against a purchase order. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created draft.</returns>
    [HttpPost("", Name = "goods-receiving.store")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GoodsReceiptDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateGoodsReceiptCommand> validator, CancellationToken cancellationToken)
    {
        var command = await GoodsReceivingPayload.ReceiptAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var receipt = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("goods_receiving.messages.saved", "The goods receipt was saved as a draft.", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("goods-receiving.show", new { id = receipt.Id, version = "1" }, ApiResponse.Success(receipt, message));
    }

    /// <summary>Gets a goods receipt with its lines and tracking.</summary>
    /// <param name="id">The receipt identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receipt.</returns>
    [HttpGet("{id:guid}", Name = "goods-receiving.show")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<GoodsReceiptDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var receipt = await mediator.Send(new GetGoodsReceiptQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("goods_receiving.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(receipt, message));
    }

    private async Task<IActionResult> ListAsync(GoodsReceiptFilterQuery filters, CancellationToken cancellationToken)
    {
        var query = new ListGoodsReceiptsQuery(GridRequestReader.Read(Request.Query), filters.ReceiptNumber, filters.SupplierDdtNumber, filters.PoNumber, filters.SupplierId, filters.WarehouseId, filters.Status, filters.PackageCondition, filters.ArrivalFrom, filters.ArrivalTo);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("goods_receiving.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
