// <copyright file="WmsPalletBuildsController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.Wms.Pallets;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Multi-order pallet consolidation.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/pallet-builds")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsPalletBuildsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Plans pallets.</summary>
    /// <param name="body">The criteria.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan.</returns>
    [HttpPost("plan", Name = "wms.pallet-builds.plan")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<PalletPlanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Plan([FromBody] JsonElement body, [FromServices] IValidator<PlanPalletsQuery> validator, CancellationToken cancellationToken)
    {
        var query = await WmsPalletPayload.PlanAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var plan = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.pallet_plan_retrieved", "Pallet plan", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(plan, message));
    }

    /// <summary>Builds pallets.</summary>
    /// <param name="body">The criteria.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The built pallets.</returns>
    [HttpPost("", Name = "wms.pallet-builds.store")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PalletBuildDto>>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<BuildPalletsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsPalletPayload.BuildAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var builds = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.pallets_built", "Pallets built", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(builds, message));
    }

    /// <summary>Lists pallet builds.</summary>
    /// <param name="filters">The filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of pallets.</returns>
    [HttpGet("", Name = "wms.pallet-builds.index")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PalletBuildDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Index([FromQuery] ShipmentFilterQuery filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return ListAsync(filters, cancellationToken);
    }

    /// <summary>Reads a pallet build.</summary>
    /// <param name="id">The pallet.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requested pallet.</returns>
    [HttpGet("{id:guid}", Name = "wms.pallet-builds.show")]
    [ModuleAccess(WmsModule.Key)]
    [ProducesResponseType<ApiResponse<PalletBuildDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        RespondAsync(new GetPalletBuildQuery(id), "wms.messages.pallet_retrieved", "Pallet retrieved", cancellationToken);

    /// <summary>Takes a pallet apart.</summary>
    /// <param name="id">The pallet.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dissolved pallet.</returns>
    [HttpPost("{id:guid}/dissolve", Name = "wms.pallet-builds.dissolve")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PalletBuildDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Dissolve(Guid id, CancellationToken cancellationToken) =>
        RespondAsync(new DissolvePalletBuildCommand(id), "wms.messages.pallet_dissolved", "Pallet dissolved", cancellationToken);

    private async Task<IActionResult> RespondAsync(IRequest<PalletBuildDto> request, string key, string fallback, CancellationToken cancellationToken)
    {
        var build = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(build, message));
    }

    private async Task<IActionResult> ListAsync(ShipmentFilterQuery filters, CancellationToken cancellationToken)
    {
        var query = new ListPalletBuildsQuery(GridRequestReader.Read(Request.Query), filters.WarehouseId, filters.Status, filters.Search);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("wms.messages.pallets_retrieved", "Pallet builds", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
