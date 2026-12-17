// <copyright file="CmmsAssetsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Cmms;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Cmms.Assets;
using FatturaFacile.Application.Cmms.Meters;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Maintenance asset registry and its meters.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/cmms/assets")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CmmsAssetsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "cmms";

    /// <summary>Lists the assets.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "cmms.assets.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CmmsAssetDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var filters = new CmmsAssetFilters
        {
            AssetLevel = Text("asset_level"),
            OperationalStatus = Text("operational_status"),
            Criticality = Text("criticality"),
            ParentId = Id("parent_id"),
            Search = Text("search") ?? Text("q"),
        };
        var result = await mediator.Send(new ListCmmsAssetsQuery(GridRequestReader.Read(Request.Query), filters), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("cmms.message.assets", "Assets", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Reads the nested asset hierarchy.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet("tree", Name = "cmms.assets.tree")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CmmsAssetTreeNodeDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Tree(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCmmsAssetTreeQuery(Id("root_id")), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.assets", "Assets", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Registers an asset.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "cmms.assets.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CmmsAssetDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateCmmsAssetCommand> validator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CmmsPayload.Create(body, validator), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.asset_saved", "Asset saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Reads an asset.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "cmms.assets.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CmmsAssetDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCmmsAssetQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.asset", "Asset", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes an asset.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}", Name = "cmms.assets.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CmmsAssetDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateCmmsAssetCommand> validator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CmmsPayload.Update(id, body, validator), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.asset_saved", "Asset saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes an asset without components and history.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}", Name = "cmms.assets.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCmmsAssetCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.asset_deleted", "Asset deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    /// <summary>Moves an asset and its subtree.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/move", Name = "cmms.assets.move")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CmmsAssetDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Move(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<MoveCmmsAssetCommand> validator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CmmsPayload.Move(id, body, validator), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.asset_moved", "Asset moved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the meter readings of an asset.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/meter-readings", Name = "cmms.assets.readings.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CmmsReadingDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Readings(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCmmsReadingsQuery(id, GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("cmms.message.readings", "Meter readings", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Enters a meter reading by hand.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/meter-readings", Name = "cmms.assets.readings.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CmmsReadingDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreReading(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RecordCmmsReadingCommand> validator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CmmsPayload.Reading(id, body, validator), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.reading_saved", "Reading recorded", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private string? Text(string key) => Request.Query[key].ToString() is { Length: > 0 } value ? value : null;

    private Guid? Id(string key) => Guid.TryParse(Text(key), out var id) ? id : null;
}
