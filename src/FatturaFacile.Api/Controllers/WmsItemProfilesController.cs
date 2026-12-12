// <copyright file="WmsItemProfilesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Wms;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Wms.ItemProfiles;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The logistic profiles (packed dimensions, stackability) of the stock items, module "wms" (Laravel "ItemLogisticsProfileController"): list, save and reset. The id of a profile is the id of the stock item.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/packing/item-profiles")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsItemProfilesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the active stock items with their profile, by SKU.</summary>
    /// <param name="search">Part of the SKU or the name.</param>
    /// <param name="missing">True to keep only the items without complete dimensions.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of items, or the distinct values of a column.</returns>
    [HttpGet("", Name = "wms.packing.item-profiles.index")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ItemProfileDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "search")] string? search,
        [FromQuery(Name = "missing")] string? missing,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListItemProfilesQuery(GridRequestReader.Read(Request.Query), search, missing), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("wms.messages.item_profiles_retrieved", "Item profiles", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Saves the profile of a stock item: the profile is replaced as a whole.</summary>
    /// <param name="id">The stock item.</param>
    /// <param name="body">The dimensions and the stackability.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The item with its profile.</returns>
    [HttpPut("{id:guid}", Name = "wms.packing.item-profiles.update")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ItemProfileDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateItemProfileCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPayload.UpdateItemProfileAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var profile = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.item_profile_updated", "Item profile saved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(profile, message));
    }

    /// <summary>Resets the profile of a stock item: no dimensions, stackable.</summary>
    /// <param name="id">The stock item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id:guid}", Name = "wms.packing.item-profiles.destroy")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteItemProfileCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
