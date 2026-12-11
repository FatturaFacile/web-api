// <copyright file="InventoryLabelsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Inventory;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Labels;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Product labels of the active tenant (Laravel "ProductLabelController", module "inventory"): the label sheet presets and the
/// PDF sheet of product labels.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/inventory/labels")]
[RequireTenantContext]
public sealed class InventoryLabelsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module guarding the inventory endpoints.
    /// </summary>
    public const string Module = "inventory";

    private static readonly string[] Truthy = ["1", "true", "on", "yes"];

    /// <summary>
    /// Lists the factory presets plus the custom presets of the current tenant.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The presets.</returns>
    [HttpGet("presets", Name = "inventory.labels.presets")]
    [Produces("application/json")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LabelPresetDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Presets(CancellationToken cancellationToken)
    {
        var presets = await mediator.Send(new ListLabelPresetsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("labels.messages.presets", "Label presets retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(presets, message));
    }

    /// <summary>
    /// Renders the barcode of an item, lot, serial number, bin or package as SVG markup or a base64 PNG.
    /// </summary>
    /// <param name="body">The kind of record, the record, the symbology ("ean13" or "code39") and the format.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rendered label.</returns>
    [HttpPost("barcode", Name = "inventory.labels.barcode")]
    [Produces("application/json")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<BarcodeLabelDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Barcode([FromBody] JsonElement body, [FromServices] IValidator<RenderBarcodeLabelQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new RenderBarcodeLabelQuery
        {
            Target = reader.ReadString(body, "target"),
            Id = reader.ReadGuid(body, "id"),
            Symbology = reader.ReadString(body, "symbology"),
            Format = reader.ReadString(body, "format"),
        };
        var label = await mediator.Send(await reader.EnsureTypesAsync(query, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("inventory.labels.barcode_rendered", "Barcode rendered successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(label, message));
    }

    /// <summary>
    /// Prints the location labels of bins as ZPL for a label printer; the PDF sheet is not available yet.
    /// </summary>
    /// <param name="body">The bins, the format ("zpl" or "pdf") and the optional size ("100x50" or "50x25").</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The labels.</returns>
    [HttpPost("locations", Name = "inventory.labels.locations")]
    [Produces("text/plain", "application/json")]
    [ModuleAccess(Module)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "text/plain")]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Locations([FromBody] JsonElement body, [FromServices] IValidator<RenderLocationLabelsQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new RenderLocationLabelsQuery
        {
            BinIds = reader.ReadStringList(body, "bin_ids"),
            Format = reader.ReadString(body, "format"),
            Size = reader.ReadString(body, "size"),
        };
        var file = await mediator.Send(await reader.EnsureTypesAsync(query, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType);
    }

    /// <summary>
    /// Prints a sheet of product labels as a PDF: a download by default, displayed in the browser with "?inline=1".
    /// </summary>
    /// <param name="body">The layout, the products and the content options.</param>
    /// <param name="inline">Whether the PDF is displayed in the browser instead of downloaded.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpPost("print", Name = "inventory.labels.print")]
    [Produces("application/pdf", "application/json")]
    [ModuleAccess(Module)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "application/pdf")]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Print([FromBody] JsonElement body, [FromQuery] string? inline, [FromServices] IValidator<PrintLabelsCommand> validator, CancellationToken cancellationToken)
    {
        var payload = PrintLabelsPayload.Parse(body, InlineRequested(inline));
        var file = await mediator.Send(await payload.EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        Response.Headers.ContentDisposition = (file.Inline ? "inline" : "attachment") + "; filename=\"" + file.FileName + "\"";
        return File(file.Content.ToArray(), "application/pdf");
    }

    private static bool InlineRequested(string? inline) =>
        Truthy.Contains(inline?.Trim() ?? string.Empty, StringComparer.OrdinalIgnoreCase);
}
