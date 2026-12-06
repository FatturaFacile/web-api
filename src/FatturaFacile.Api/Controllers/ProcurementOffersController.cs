// <copyright file="ProcurementOffersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Procurement.Catalogs;
using FatturaFacile.Application.Procurement.PriceChecks;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The purchasing price helpers of the procurement module: the offers of every supplier for an item (Laravel
/// "SupplierCatalogController::offers") and the price check of invoice lines against an order ("PurchasePriceCheckController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ProcurementModule.Route)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProcurementOffersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Compares the valid offers of every active catalogue entry of an internal SKU for a quantity (1 by default), cheapest
    /// first. The "sku" query parameter is required.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The offers.</returns>
    [HttpGet("offers", Name = "procurement.offers")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SupplierOfferDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Offers(CancellationToken cancellationToken)
    {
        var offers = await mediator.Send(ProcurementInsightsHttp.ReadOffers(Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.offers_retrieved", "Supplier offers retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(offers, message));
    }

    /// <summary>
    /// Compares invoice lines (sent in the body, or read from the XML of a supplier invoice) with the lines of an order and the
    /// list prices of their catalogue entries. Nothing is written.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The comparison of every line.</returns>
    [HttpPost("price-checks", Name = "procurement.price-checks")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PriceCheckDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PriceCheck([FromBody] JsonElement body, [FromServices] IValidator<CheckPurchasePricesQuery> validator, CancellationToken cancellationToken)
    {
        var query = await PriceCheckPayload.Parse(body).EnsureAsync(validator, cancellationToken).ConfigureAwait(false);
        var check = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.price_check_completed", "Price check completed successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(check, message));
    }
}
