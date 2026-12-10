// <copyright file="InventoryBinsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Bins;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Warehouse bins of the active tenant (Laravel "WarehouseBinController", module "inventory"): the bin rules, capacity and lock.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/bins")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryBinsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Updates the supplied rules of a bin and returns its capacity description. Send an "Idempotency-Key" header to make retries
    /// safe.
    /// </summary>
    /// <param name="id">The bin.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bin and its occupancy.</returns>
    [HttpPatch("{id:guid}", Name = "inventory.bins.update")]
    [ModuleAccess(InventoryLabelsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BinDescriptionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateWarehouseBinCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(BinPayload.Update(body, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var bin = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.bins.updated", "Bin updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(bin, message));
    }
}
