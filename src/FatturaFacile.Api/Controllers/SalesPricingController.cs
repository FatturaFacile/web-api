// <copyright file="SalesPricingController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.Pricing;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The price determination of the sales documents (Laravel "SalesPricingController::price", module "invoicing").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sales/pricing")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SalesPricingController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Determines the unit price and the discount a document line gets ("product_id" required; "contact_id", "quantity",
    /// "date", "price_list_id", "discount_policy_id" and "order_amount" optional).
    /// </summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The price of the line.</returns>
    [HttpGet("price", Name = "sales.pricing.price")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<SalesPriceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Price([FromServices] IValidator<DetermineSalesPriceQuery> validator, CancellationToken cancellationToken)
    {
        var fields = Request.Query.ToJsonObject();
        var reader = new JsonFieldReader();
        var query = new DetermineSalesPriceQuery
        {
            ProductId = reader.ReadGuid(fields, "product_id"),
            ContactId = reader.ReadGuid(fields, "contact_id"),
            Quantity = reader.ReadDecimal(fields, "quantity"),
            Date = reader.ReadDateOnly(fields, "date"),
            PriceListId = reader.ReadGuid(fields, "price_list_id"),
            DiscountPolicyId = reader.ReadGuid(fields, "discount_policy_id"),
            OrderAmount = reader.ReadDecimal(fields, "order_amount"),
        };
        var price = await mediator.Send(await reader.EnsureTypesAsync(query, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.price_determined", "Price determined", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(price, message));
    }
}
