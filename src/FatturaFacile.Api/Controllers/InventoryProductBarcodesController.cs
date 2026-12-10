// <copyright file="InventoryProductBarcodesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Barcodes;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The barcode image of a product (Laravel "ProductBarcodeController", module "inventory").
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/products/{id:guid}/barcode")]
[RequireTenantContext]
public sealed class InventoryProductBarcodesController(ISender mediator) : ControllerBase
{
    /// <summary>
    /// Renders the barcode of a product as an SVG or PNG image, encoding its barcode or, when it has none, its SKU. The final
    /// encoded value is returned in the "X-Barcode-Value" header.
    /// </summary>
    /// <param name="id">The product.</param>
    /// <param name="type">The barcode type: ean13, ean8, code128 (the default), code39 or qrcode.</param>
    /// <param name="format">The image format: svg (the default) or png.</param>
    /// <param name="scale">The width of a module in pixels (1 to 10).</param>
    /// <param name="height">The height in pixels (10 to 300).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The image.</returns>
    [HttpGet(Name = "inventory.products.barcode")]
    [Produces("image/svg+xml", "image/png", "application/json")]
    [ModuleAccess(InventoryLabelsController.Module)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "image/svg+xml", "image/png")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Show(Guid id, [FromQuery] string? type, [FromQuery] string? format, [FromQuery] string? scale, [FromQuery] string? height, CancellationToken cancellationToken)
    {
        var image = await mediator.Send(
            new GetProductBarcodeQuery(id) { Type = type, Format = format, Scale = scale, Height = height },
            cancellationToken).ConfigureAwait(false);
        Response.Headers["X-Barcode-Value"] = HeaderText(image.Value);
        Response.Headers["X-Barcode-Type"] = image.Type;
        return File(image.Content.ToArray(), image.ContentType);
    }

    private static string HeaderText(string value) =>
        value.All(c => c is >= ' ' and <= '~') ? value : Uri.EscapeDataString(value);
}
