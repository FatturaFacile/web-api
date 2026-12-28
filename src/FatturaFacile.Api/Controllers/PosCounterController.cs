// <copyright file="PosCounterController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.PointOfSale;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The offline catalog and the counter lookups of the point of sale.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/pos-terminal")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
[ModuleAccess(PosModule.Name)]
public sealed class PosCounterController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The catalog a till caches to sell offline.</summary>
    /// <param name="posTerminalId">The till.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("catalog-snapshot", Name = "api.v1.pos-terminal.catalog-snapshot")]
    [ProducesResponseType<ApiResponse<PosCatalogSnapshotDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CatalogSnapshot([FromQuery(Name = "pos_terminal_id")] Guid? posTerminalId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPosCatalogSnapshotQuery(posTerminalId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pos_terminal.listed", "POS data retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Quick-creates a customer at the counter; an existing one with the same tax identifiers is returned.</summary>
    /// <param name="body">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("customers/quick", Name = "api.v1.pos-terminal.customers.quick")]
    [ModuleAccess(PosModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PosCustomerDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> QuickCustomer([FromBody] CreateQuickPosCustomerCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pos_terminal.customer_saved", "Customer saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Looks a gift card up by its code.</summary>
    /// <param name="body">The code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("gift-cards/lookup", Name = "api.v1.pos-terminal.gift-cards.lookup")]
    [ProducesResponseType<ApiResponse<PosGiftCardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> GiftCard([FromBody] LookupPosGiftCardCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pos_terminal.listed", "POS data retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Looks the loyalty points of a customer up.</summary>
    /// <param name="body">The customer and till.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("loyalty/lookup", Name = "api.v1.pos-terminal.loyalty.lookup")]
    [ProducesResponseType<ApiResponse<PosLoyaltyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Loyalty([FromBody] LookupPosLoyaltyCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pos_terminal.listed", "POS data retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
