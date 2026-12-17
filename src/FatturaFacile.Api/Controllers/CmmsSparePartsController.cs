// <copyright file="CmmsSparePartsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Cmms;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Cmms.SpareParts;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Spare parts of the maintenance assets.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/cmms")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CmmsSparePartsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "cmms";

    /// <summary>Lists the bill of materials of an asset.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet("assets/{id:guid}/spare-parts", Name = "cmms.assets.spare_parts.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CmmsSparePartDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ForAsset(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCmmsAssetSparePartsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.spare_parts", "Spare parts", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Adds a spare part to an asset.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("assets/{id:guid}/spare-parts", Name = "cmms.assets.spare_parts.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CmmsSparePartDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> StoreForAsset(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreateCmmsSparePartCommand> validator, CancellationToken cancellationToken) =>
        CreateAsync(CmmsPlanPayload.CreateSparePart(id, body, validator), cancellationToken);

    /// <summary>Lists the spare parts.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet("spare-parts", Name = "cmms.spare_parts.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CmmsSparePartDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var filters = new CmmsSparePartFilters
        {
            AssetId = Guid.TryParse(Text("asset_id"), out var asset) ? asset : null,
            IsCritical = Text("is_critical") is { } flag ? string.Equals(flag, "1", StringComparison.Ordinal) || string.Equals(flag, "true", StringComparison.OrdinalIgnoreCase) : null,
            Health = Text("health"),
            Search = Text("search") ?? Text("q"),
        };
        var result = await mediator.Send(new ListCmmsSparePartsQuery(GridRequestReader.Read(Request.Query), filters), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("cmms.message.spare_parts", "Spare parts", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Adds a spare part.</summary>
    /// <param name="body">The body, with the asset.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("spare-parts", Name = "cmms.spare_parts.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CmmsSparePartDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateCmmsSparePartCommand> validator, CancellationToken cancellationToken) =>
        CreateAsync(CmmsPlanPayload.CreateSparePart(assetId: null, body, validator), cancellationToken);

    /// <summary>Changes a spare part.</summary>
    /// <param name="id">The spare part.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPut("spare-parts/{id:guid}", Name = "cmms.spare_parts.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CmmsSparePartDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateCmmsSparePartCommand> validator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CmmsPlanPayload.UpdateSparePart(id, body, validator), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.spare_part_saved", "Spare part saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Removes a spare part.</summary>
    /// <param name="id">The spare part.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("spare-parts/{id:guid}", Name = "cmms.spare_parts.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCmmsSparePartCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.spare_part_deleted", "Spare part removed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    private async Task<IActionResult> CreateAsync(CreateCmmsSparePartCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.spare_part_saved", "Spare part saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private string? Text(string key) => Request.Query[key].ToString() is { Length: > 0 } value ? value : null;
}
