// <copyright file="SalesBackordersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.Orders;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The backorders: the order lines still to be delivered of the open orders (Laravel
/// "SalesOrderFulfillmentController::backorders", module "invoicing").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sales/backorders")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SalesBackordersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the order lines still to be delivered, oldest order first ("contact_id" and "product_id" filters, grid protocol,
    /// "per_page" from 5 to 100).
    /// </summary>
    /// <param name="contactId">Restricts the lines to the orders of a customer.</param>
    /// <param name="productId">Restricts the lines to a product.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "sales.backorders.index")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BackorderLineDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "contact_id")] string? contactId,
        [FromQuery(Name = "product_id")] string? productId,
        CancellationToken cancellationToken)
    {
        var query = new ListBackordersQuery(GridRequestReader.Read(Request.Query), QueryGuids.Read(contactId), QueryGuids.Read(productId));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("sales.messages.backorders_list", "Backorders retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
