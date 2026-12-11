// <copyright file="GoodsReceivingLookupsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.GoodsReceiving.Lookups;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The lookups of the receiving workbench, module "procurement" (Laravel "GoodsReceivingLookupController"): warehouses, storage
/// locations, suppliers, stock items and the purchase orders that can still receive goods.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/goods-receipts")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class GoodsReceivingLookupsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the active warehouses by code.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The warehouses.</returns>
    [HttpGet("lookups/warehouses", Name = "goods-receiving.lookups.warehouses")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WarehouseLookupDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Warehouses(CancellationToken cancellationToken) =>
        await ListedAsync(await mediator.Send(new ListLookupWarehousesQuery(), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Lists the storage bins of a warehouse by code, 1000 at most.</summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bins; empty when the warehouse is missing or unknown.</returns>
    [HttpGet("lookups/locations", Name = "goods-receiving.lookups.locations")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LocationLookupDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Locations([FromQuery(Name = "warehouse_id")] string? warehouseId, CancellationToken cancellationToken) =>
        await ListedAsync(await mediator.Send(new ListLookupLocationsQuery(warehouseId), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Finds suppliers by company name or code, 25 at most.</summary>
    /// <param name="q">The text to look for.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The suppliers.</returns>
    [HttpGet("lookups/suppliers", Name = "goods-receiving.lookups.suppliers")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SupplierLookupDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Suppliers([FromQuery(Name = "q")] string? q, CancellationToken cancellationToken) =>
        await ListedAsync(await mediator.Send(new ListLookupSuppliersQuery(q), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Finds stock items by SKU, name or barcode, 25 at most.</summary>
    /// <param name="q">The text to look for.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The items.</returns>
    [HttpGet("lookups/items", Name = "goods-receiving.lookups.items")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ItemLookupDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Items([FromQuery(Name = "q")] string? q, CancellationToken cancellationToken) =>
        await ListedAsync(await mediator.Send(new ListLookupItemsQuery(q), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Finds the purchase orders that can still receive goods by order number, supplier, item or scanned barcode, 25 at most,
    /// with the open lines, tolerances and tracking requirements.
    /// </summary>
    /// <param name="q">The text to look for.</param>
    /// <param name="barcode">The barcode scanned at the dock.</param>
    /// <param name="supplierId">The supplier to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The orders.</returns>
    [HttpGet("po-lookup", Name = "goods-receiving.po-lookup")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PurchaseOrderLookupDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> PurchaseOrders(
        [FromQuery(Name = "q")] string? q,
        [FromQuery(Name = "barcode")] string? barcode,
        [FromQuery(Name = "supplier_id")] string? supplierId,
        CancellationToken cancellationToken) =>
        await ListedAsync(await mediator.Send(new PurchaseOrderLookupQuery(q, barcode, supplierId), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    private async Task<IActionResult> ListedAsync<T>(IReadOnlyList<T> rows, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync("goods_receiving.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rows, message));
    }
}
