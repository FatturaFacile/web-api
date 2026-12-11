// <copyright file="InventoryWarrantiesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Repairs;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The warranty of the serial numbers of the active tenant (Laravel "RepairOrderController::lookup", module "inventory").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/warranties")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryWarrantiesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Looks up the warranty of a serial number by its text ("serial_number", required): the purchase, the warranty dates and terms, the
    /// warranty status today and the repairs that are not over.
    /// </summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The warranty.</returns>
    [HttpGet("lookup", Name = "inventory.warranties.lookup")]
    [ModuleAccess(InventoryLabelsController.Module)]
    [ProducesResponseType<ApiResponse<SerialWarrantyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Lookup([FromServices] IValidator<LookupWarrantyQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = await reader.EnsureTypesAsync(RepairPayload.Lookup(InventoryQuery.AsObject(Request.Query), reader), validator, cancellationToken).ConfigureAwait(false);
        var warranty = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.warranties.retrieved", "Warranty retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(warranty, message));
    }
}
