// <copyright file="ItalianVatGoodsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ItalianVat;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ItalianVat.Goods;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The register of the goods held on account of third parties (Laravel "ThirdPartyGoodsController", module "italian_vat").
/// Send an "Idempotency-Key" header to make retries of the writes safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ItalianVatModule.Route)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ItalianVatGoodsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the movements in protocol order.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The movements.</returns>
    [HttpGet("goods-movements", Name = "italian-vat.goods.index")]
    [ModuleAccess(ItalianVatModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ItalianVatGoodsMovementDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var query = new ListItalianVatGoodsMovementsQuery(reader.ReadGuid("contact_id"), reader.ReadDate("from"), reader.ReadDate("to"));
        _ = reader.ReadDate("as_of");
        reader.ThrowIfInvalid();
        return Ok(ApiResponse.Success(await mediator.Send(query, cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Records a movement with the next protocol number; goods cannot leave the custody beyond what was received.
    /// </summary>
    /// <param name="body">The movement.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recorded movement.</returns>
    [HttpPost("goods-movements", Name = "italian-vat.goods.store")]
    [ModuleAccess(ItalianVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ItalianVatGoodsMovementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<RecordItalianVatGoodsMovementCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ItalianVatGoodsPayloads.ReadMovementAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var movement = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("italian_vat.messages.movement_registered", "Movement registered", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(movement, message));
    }

    /// <summary>
    /// Quantity and value still held for each third party, per description and unit.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The balances.</returns>
    [HttpGet("goods-balances", Name = "italian-vat.goods.balances")]
    [ModuleAccess(ItalianVatModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ItalianVatGoodsBalanceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Balances(CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var query = new GetItalianVatGoodsBalancesQuery(reader.ReadGuid("contact_id"), reader.ReadDate("from"), reader.ReadDate("to"), reader.ReadDate("as_of"));
        reader.ThrowIfInvalid();
        return Ok(ApiResponse.Success(await mediator.Send(query, cancellationToken).ConfigureAwait(false)));
    }
}
