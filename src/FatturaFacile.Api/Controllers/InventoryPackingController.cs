// <copyright file="InventoryPackingController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Packing;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The packing calculator of the active tenant (Laravel "StockPackingController@calculate", module "inventory").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/packing")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryPackingController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Plans cartons, pallets, net and gross weight and volume from the packaging data of items, without changing anything.
    /// </summary>
    /// <param name="body">The items with their quantities.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan of each item and the totals.</returns>
    [HttpPost("calculate", Name = "inventory.packing.calculate")]
    [ModuleAccess(InventoryLabelsController.Module)]
    [ProducesResponseType<ApiResponse<PackingPlanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Calculate([FromBody] JsonElement body, [FromServices] IValidator<CalculatePackingQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var items = reader.ReadArray(body, "items");
        var query = new CalculatePackingQuery
        {
            Items = items.HasValue && items.Value is not null
                ? new Optional<IReadOnlyList<PackingLineInput>?>([.. items.Value.Select((line, index) => Line(line, index, reader))])
                : default,
        };
        var plan = await mediator.Send(await reader.EnsureTypesAsync(query, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.packing.calculated", "Packing calculated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(plan, message));
    }

    private static PackingLineInput Line(JsonElement element, int index, JsonFieldReader reader)
    {
        var prefix = "items." + index.ToString(CultureInfo.InvariantCulture) + ".";
        return new PackingLineInput(
            reader.ReadGuid(element, "stock_item_id", prefix + "stock_item_id"),
            reader.ReadDecimal(element, "quantity", prefix + "quantity"));
    }
}
