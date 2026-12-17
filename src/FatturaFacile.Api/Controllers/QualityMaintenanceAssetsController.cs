// <copyright file="QualityMaintenanceAssetsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.QualityMaintenance;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.QualityMaintenance.Assets;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Plant assets.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/qmc/assets")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class QualityMaintenanceAssetsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "quality_maintenance";

    /// <summary>Lists the plant assets, nested when tree is set.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "qmc.assets.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PlantAssetDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var filters = new PlantAssetFilters
        {
            Criticality = Text("criticality"),
            Status = Text("status"),
            NodeType = Text("node_type"),
            ParentAssetId = Id("parent_asset_id"),
            Search = Text("q"),
            IncludeClosed = Flag("include_closed"),
        };
        if (Flag("tree"))
        {
            var tree = await mediator.Send(new GetPlantAssetTreeQuery(filters), cancellationToken).ConfigureAwait(false);
            var title = await messages.TranslateAsync("qmc.message.assets", "Plant assets", cancellationToken).ConfigureAwait(false);
            return Ok(ApiResponse.Success(tree, title));
        }

        var result = await mediator.Send(new ListPlantAssetsQuery(GridRequestReader.Read(Request.Query), filters), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("qmc.message.assets", "Plant assets", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Reads the plant profile of an asset.</summary>
    /// <param name="assetId">The asset.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{assetId:guid}/profile", Name = "qmc.assets.profile.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PlantAssetDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Profile(Guid assetId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPlantAssetQuery(assetId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.asset", "Plant asset", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates or changes the plant profile of an asset.</summary>
    /// <param name="assetId">The asset.</param>
    /// <param name="body">The profile.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{assetId:guid}/profile", Name = "qmc.assets.profile.save")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PlantAssetDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SaveProfile(Guid assetId, [FromBody] JsonElement body, [FromServices] IValidator<SavePlantAssetProfileCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QmcPlantPayload.ProfileAsync(assetId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.asset_saved", "Plant profile saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Updates running hours and cycles.</summary>
    /// <param name="assetId">The asset.</param>
    /// <param name="body">The values.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{assetId:guid}/meter", Name = "qmc.assets.meter")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PlantAssetDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Meter(Guid assetId, [FromBody] JsonElement body, [FromServices] IValidator<RecordPlantMeterCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QmcPlantPayload.MeterAsync(assetId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.meter_recorded", "Meter recorded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reads plans, work orders and readings of an asset.</summary>
    /// <param name="assetId">The asset.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{assetId:guid}/history", Name = "qmc.assets.history")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PlantAssetHistoryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> History(Guid assetId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPlantAssetHistoryQuery(assetId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.asset_history", "Asset history", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the condition readings of an asset.</summary>
    /// <param name="assetId">The asset.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{assetId:guid}/readings", Name = "qmc.assets.readings")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ConditionReadingDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Readings(Guid assetId, CancellationToken cancellationToken)
    {
        var query = new ListConditionReadingsQuery(assetId, GridRequestReader.Read(Request.Query), Id("rule_id"), Text("status"), Day("from"), Day("to"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("qmc.message.condition_readings", "Condition readings", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    private string? Text(string key) => Request.Query[key].ToString() is { Length: > 0 } value ? value : null;

    private Guid? Id(string key) => Guid.TryParse(Text(key), out var id) ? id : null;

    private bool Flag(string key) => string.Equals(Text(key), "1", StringComparison.Ordinal) || string.Equals(Text(key), "true", StringComparison.OrdinalIgnoreCase);

    private DateOnly? Day(string key) => DateOnly.TryParse(Text(key), CultureInfo.InvariantCulture, out var day) ? day : null;

}
