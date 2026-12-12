// <copyright file="InventoryZonesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Warehouses;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The zones of the warehouses of the active tenant (Laravel "WarehouseStructureController::updateZone", module "inventory").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/zones")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryZonesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Renames a zone or changes its type; turning a zone into quarantine or transit takes its stock out of reservations and picking at
    /// once. A field that is not sent stays as it is. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The zone.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed zone.</returns>
    [HttpPatch("{id:guid}", Name = "inventory.zones.update")]
    [ModuleAccess(InventoryLabelsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WarehouseZoneDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateWarehouseZoneCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = await reader.EnsureTypesAsync(WarehousePayload.Zone(body, reader, id), validator, cancellationToken).ConfigureAwait(false);
        var zone = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.zones.updated", "Warehouse zone updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(zone, message));
    }
}
