// <copyright file="SalesOrderLinesController.cs" company="Fattura Facile">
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
/// The cross-order list of sales order lines (Laravel "SalesOrderLineController", module "invoicing").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sales/order-lines")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SalesOrderLinesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the lines of the orders that are not cancelled, newest first, with the fulfillment tracking of each line.
    /// </summary>
    /// <param name="contactId">Restricts the lines to the orders of a customer.</param>
    /// <param name="productId">Restricts the lines to a product.</param>
    /// <param name="open">Keeps only the lines that are not fully delivered ("1", "true", "on" or "yes").</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "sales.order-lines.index")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SalesOrderLineDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "contact_id")] string? contactId,
        [FromQuery(Name = "product_id")] string? productId,
        [FromQuery] string? open,
        CancellationToken cancellationToken)
    {
        var query = new ListSalesOrderLinesQuery(
            GridRequestReader.Read(Request.Query),
            ReadGuid(contactId),
            ReadGuid(productId),
            IsTruthy(open));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("sales.messages.order_lines_list", "Order lines retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    private static Guid? ReadGuid(string? value) =>
        Guid.TryParse(value, out var id) ? id : MissingOrInvalid(value);

    private static Guid? MissingOrInvalid(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : Guid.Empty;

    private static bool IsTruthy(string? value) =>
        value is not null && new[] { "1", "true", "on", "yes" }.Contains(value.Trim(), StringComparer.OrdinalIgnoreCase);
}
