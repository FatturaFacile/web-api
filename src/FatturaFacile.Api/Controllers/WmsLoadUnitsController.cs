// <copyright file="WmsLoadUnitsController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.Wms.LoadUnits;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The load units (pallets, cartons and other containers) of the company, module "wms" (Laravel "LoadUnitController"): list, create, show
/// and delete. The packing, nesting, move, seal and label operations arrive with the next WMS slices.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/load-units")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsLoadUnitsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the load units, newest first, with their rolled-up weights.</summary>
    /// <param name="filters">The filters: warehouse, bin, status, container type and search.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of load units, or the distinct values of a column.</returns>
    [HttpGet("", Name = "wms.load-units.index")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LoadUnitDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Index([FromQuery] LoadUnitFilterQuery filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return ListAsync(filters, cancellationToken);
    }

    /// <summary>
    /// Creates an empty load unit with its license plate number (allocated when not sent) and an SSCC-18. Send an "Idempotency-Key" header to
    /// make retries safe.
    /// </summary>
    /// <param name="body">The load unit.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the load unit.</returns>
    [HttpPost("", Name = "wms.load-units.store")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LoadUnitDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateLoadUnitCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPayload.CreateLoadUnitAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var unit = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.load_unit_created", "Load unit created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(unit, message));
    }

    /// <summary>Shows a load unit with its bin, warehouse and rolled-up weights.</summary>
    /// <param name="id">The load unit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The load unit with its warehouse, bin and weights.</returns>
    [HttpGet("{id:guid}", Name = "wms.load-units.show")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<LoadUnitDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var unit = await mediator.Send(new GetLoadUnitQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.load_unit_retrieved", "Load unit retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(unit, message));
    }

    /// <summary>
    /// Deletes a load unit (soft delete) that holds no goods and no nested unit and is not staged or shipped. Send an "Idempotency-Key" header
    /// to make retries safe.
    /// </summary>
    /// <param name="id">The load unit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204 without content.</returns>
    [HttpDelete("{id:guid}", Name = "wms.load-units.destroy")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteLoadUnitCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Shows the unit with its content and every unit nested in it.</summary>
    /// <param name="id">The unit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/tree", Name = "wms.load-units.tree")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<LoadUnitTreeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Tree(Guid id, CancellationToken cancellationToken)
    {
        var tree = await mediator.Send(new GetLoadUnitTreeQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.load_unit_tree_retrieved", "Load unit content", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(tree, message));
    }

    /// <summary>Renders the pallet label of the unit as ZPL (default), HTML or PDF.</summary>
    /// <param name="id">The unit.</param>
    /// <param name="format">zpl, html or pdf.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/label", Name = "wms.load-units.label")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Label(Guid id, [FromQuery] string? format, CancellationToken cancellationToken)
    {
        var label = await mediator.Send(new GetLoadUnitLabelQuery(id, format?.ToLowerInvariant()), cancellationToken).ConfigureAwait(false);
        if (label.Pdf is { } pdf)
        {
            Response.Headers.ContentDisposition = $"inline; filename=\"{label.Payload.Sscc}.pdf\"";
            return File(pdf.ToArray(), "application/pdf");
        }

        if (string.Equals(label.Format, LoadUnitLabelFormats.Html, StringComparison.Ordinal))
        {
            var message = await messages.TranslateAsync("wms.messages.load_unit_label_retrieved", "Load unit label", cancellationToken).ConfigureAwait(false);
            return Ok(ApiResponse.Success(new { label.Payload, label.Html, label.Zpl }, message));
        }

        Response.Headers.ContentDisposition = $"inline; filename=\"{label.Payload.Sscc}.zpl\"";
        return Content(label.Zpl, "application/x-zpl; charset=utf-8");
    }

    /// <summary>Ranks the bins that can take the whole unit, each with its score breakdown.</summary>
    /// <param name="id">The unit.</param>
    /// <param name="limit">How many bins, 1 to 20.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/putaway-suggestions", Name = "wms.load-units.putaway-suggestions")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LoadUnitPutawaySuggestionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PutawaySuggestions(Guid id, [FromQuery] string? limit, CancellationToken cancellationToken)
    {
        var suggestions = await mediator.Send(new GetLoadUnitPutawaySuggestionsQuery(id, limit), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.load_unit_putaway_retrieved", "Putaway suggestions", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(suggestions, message));
    }

    private async Task<IActionResult> ListAsync(LoadUnitFilterQuery filters, CancellationToken cancellationToken)
    {
        var query = new ListLoadUnitsQuery(GridRequestReader.Read(Request.Query), filters.WarehouseId, filters.BinId, filters.Status, filters.ContainerType, filters.Search);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("wms.messages.load_units_retrieved", "Load units", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
