// <copyright file="InventoryBarcodeController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Scanning;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Barcode resolution of the active tenant (Laravel "BarcodeLookupController" and "BarcodeScanController", module "inventory"):
/// the lookup of a code and the scan of a raw (GS1) payload.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/barcode")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InventoryBarcodeController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Resolves a code to the items, lots, serial numbers and bins it identifies.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parsed code and its matches.</returns>
    [HttpGet("lookup", Name = "inventory.barcode.lookup")]
    [ModuleAccess(InventoryLabelsController.Module)]
    [ProducesResponseType<ApiResponse<BarcodeLookupResult>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Lookup(CancellationToken cancellationToken)
    {
        var (warehouse, _) = InventoryQuery.Uuid(Request.Query, "warehouse_id");
        var result = await mediator.Send(new LookupBarcodeQuery(InventoryQuery.Text(Request.Query, "code"), warehouse), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.barcode.lookup", "Barcode resolved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Scans a raw payload (bin, serial number, lot, item or GS1 composite).
    /// </summary>
    /// <param name="body">The raw payload, the symbology and the warehouse.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What the payload identifies.</returns>
    [HttpPost("scan", Name = "inventory.barcode.scan")]
    [ModuleAccess(InventoryLabelsController.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Scan([FromBody] JsonElement body, [FromServices] IValidator<ScanBarcodeQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = await reader.EnsureTypesAsync(BinPayload.Scan(body, reader), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.barcode.scanned", "Barcode scanned successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
