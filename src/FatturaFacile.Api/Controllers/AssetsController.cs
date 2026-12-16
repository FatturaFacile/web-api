// <copyright file="AssetsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AssetManagement;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AssetManagement.Assets;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The fixed assets of the asset management module: registration from a purchase document, the supplier invoice lines waiting to
/// be registered, the change of the descriptive data and the tags, module "assets" (Laravel "FixedAssetController" and
/// "AssetOperationsController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/eam/assets")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssetsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = AssetCatalogController.Module;

    private static readonly string[] TruthyValues = ["1", "true", "on", "yes"];

    /// <summary>
    /// Registers an asset from a supplier invoice line or a purchase order item with the cost of the line: nothing is posted, and
    /// each line can become one asset only. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The asset found or saved.</returns>
    [HttpPost("acquire", Name = "eam.assets.acquire")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ManagedAssetDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Acquire([FromBody] JsonElement body, [FromServices] IValidator<AcquireAssetCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AssetManagementPayload.AcquireAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.asset_registered", "Asset registered", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>
    /// Lists the supplier invoice lines that are not an asset yet, latest first. Query filters: only_capital and search
    /// (description), plus the grid parameters.
    /// </summary>
    /// <param name="onlyCapital">Whether only the lines flagged as capital goods are listed.</param>
    /// <param name="search">The text to find in the description.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of lines, or the distinct values of a column.</returns>
    [HttpGet("pending-invoice-lines", Name = "eam.assets.pending_invoice_lines")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PendingInvoiceLineDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> PendingInvoiceLines([FromQuery(Name = "only_capital")] string? onlyCapital, [FromQuery(Name = "search")] string? search, CancellationToken cancellationToken)
    {
        var only = onlyCapital is not null && Array.Exists(TruthyValues, value => string.Equals(value, onlyCapital.Trim(), StringComparison.OrdinalIgnoreCase));
        var result = await mediator.Send(new ListPendingInvoiceLinesQuery(GridRequestReader.Read(Request.Query), only, search), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("assetApi.message.pending_invoice_lines", "Pending invoice lines", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Reads the tag data of up to 200 assets, for batch label printing: "asset_ids[]" in the query.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tags.</returns>
    [HttpGet("tags", Name = "eam.assets.tags")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AssetTagDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Tags(CancellationToken cancellationToken)
    {
        var sent = Request.Query.Where(pair => string.Equals(pair.Key, "asset_ids", StringComparison.Ordinal) || string.Equals(pair.Key, "asset_ids[]", StringComparison.Ordinal)).SelectMany(pair => pair.Value).Where(value => value is not null).Select(value => value!).ToList();
        var query = new GetAssetTagsQuery { AssetIds = sent.Count == 0 ? default : new Optional<IReadOnlyList<string>?>(sent) };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.asset_tags", "Asset tags", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes the descriptive, warranty and insurance data of an asset: only the fields sent change.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The asset found or saved.</returns>
    [HttpPatch("{id:guid}", Name = "eam.assets.patch")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ManagedAssetDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateAssetCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AssetManagementPayload.AssetChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.asset_saved", "Asset saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reads the tag data of an asset: the barcode value, the QR payload and the label lines.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tag.</returns>
    [HttpGet("{id:guid}/tag", Name = "eam.assets.tag")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<AssetTagDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Tag(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAssetTagQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.asset_tag", "Asset tag", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
