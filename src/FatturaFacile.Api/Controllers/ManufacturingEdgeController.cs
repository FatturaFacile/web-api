// <copyright file="ManufacturingEdgeController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ManufacturingEdge.Gateways;
using FatturaFacile.Application.ManufacturingEdge.SignalMaps;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The edge gateways and the signal mappings of the machines, module "manufacturing".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/manufacturing")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ManufacturingEdgeController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "manufacturing";

    /// <summary>Lists the edge gateways; secrets are never returned.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("edge/gateways", Name = "manufacturing.edge.gateways.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EdgeGatewayDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Gateways(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListEdgeGatewaysQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingApi.message.gateways", "Edge gateways", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Registers an edge gateway and returns its secret once.</summary>
    /// <param name="command">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("edge/gateways", Name = "manufacturing.edge.gateways.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EdgeGatewaySecretDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreGateway([FromBody] CreateEdgeGatewayCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingApi.message.gateway_saved", "Edge gateway registered", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Lists the signal mappings.</summary>
    /// <param name="machineId">The machine.</param>
    /// <param name="protocol">The protocol.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("machine-signal-maps", Name = "manufacturing.signal_maps.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SignalMapDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> SignalMaps([FromQuery(Name = "machine_id")] Guid? machineId, [FromQuery(Name = "protocol")] string? protocol, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListSignalMapsQuery(machineId, protocol), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingApi.message.signal_maps", "Signal mappings", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates a signal mapping.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("machine-signal-maps", Name = "manufacturing.signal_maps.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SignalMapDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreSignalMap([FromBody] SignalMapBody body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SaveSignalMapCommand(Id: null, body), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingApi.message.signal_map_saved", "Signal mapping saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Replaces a signal mapping.</summary>
    /// <param name="id">The mapping.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("machine-signal-maps/{id:guid}", Name = "manufacturing.signal_maps.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SignalMapDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateSignalMap(Guid id, [FromBody] SignalMapBody body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SaveSignalMapCommand(id, body), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingApi.message.signal_map_saved", "Signal mapping saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a signal mapping.</summary>
    /// <param name="id">The mapping.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204.</returns>
    [HttpDelete("machine-signal-maps/{id:guid}", Name = "manufacturing.signal_maps.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteSignalMap(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteSignalMapCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
