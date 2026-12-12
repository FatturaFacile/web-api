// <copyright file="WmsLoadUnitActionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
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
/// The operations that change a load unit, module "wms" (Laravel "LoadUnitActionController"): pack, unpack, nest, unnest and move.
/// Split, merge, seal, reopen and damage arrive with the next WMS slice.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/wms/load-units/{id:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WmsLoadUnitActionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Packs stock of the bin into the unit.</summary>
    /// <param name="id">The unit.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed unit.</returns>
    [HttpPost("pack", Name = "wms.load-units.pack")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LoadUnitDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Pack(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<PackLoadUnitCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsLoadUnitActionPayload.PackAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(command, "wms.messages.load_unit_packed", "Stock packed", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Takes stock out of the unit.</summary>
    /// <param name="id">The unit.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed unit.</returns>
    [HttpPost("unpack", Name = "wms.load-units.unpack")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LoadUnitDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Unpack(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UnpackLoadUnitCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsLoadUnitActionPayload.UnpackAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(command, "wms.messages.load_unit_unpacked", "Stock unpacked", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Puts the unit inside a carrier unit.</summary>
    /// <param name="id">The unit.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed unit.</returns>
    [HttpPost("nest", Name = "wms.load-units.nest")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LoadUnitDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Nest(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<NestLoadUnitCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsLoadUnitActionPayload.NestAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(command, "wms.messages.load_unit_nested", "Load unit nested", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Takes the unit out of its carrier.</summary>
    /// <param name="id">The unit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed unit.</returns>
    [HttpPost("unnest", Name = "wms.load-units.unnest")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LoadUnitDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Unnest(Guid id, CancellationToken cancellationToken) =>
        RespondAsync(new UnnestLoadUnitCommand(id), "wms.messages.load_unit_unnested", "Load unit unnested", cancellationToken);

    /// <summary>Moves the unit and everything nested in it to a bin.</summary>
    /// <param name="id">The unit.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed unit.</returns>
    [HttpPost("move", Name = "wms.load-units.move")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LoadUnitDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Move(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<MoveLoadUnitCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsLoadUnitActionPayload.MoveAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(command, "wms.messages.load_unit_moved", "Load unit moved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Merges a load unit.</summary>
    /// <param name="id">The load unit.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed load unit.</returns>
    [HttpPost("merge", Name = "wms.load-units.merge")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LoadUnitDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Merge(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<MergeLoadUnitCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsLoadUnitActionPayload.MergeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(command, "wms.messages.load_unit_merged", "Load units merged", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Seals a load unit.</summary>
    /// <param name="id">The load unit.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed load unit.</returns>
    [HttpPost("seal", Name = "wms.load-units.seal")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LoadUnitDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Seal(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SealLoadUnitCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsLoadUnitActionPayload.SealAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(command, "wms.messages.load_unit_sealed", "Load unit sealed", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Damages a load unit.</summary>
    /// <param name="id">The load unit.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed load unit.</returns>
    [HttpPost("damage", Name = "wms.load-units.damage")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LoadUnitDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Damage(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<DamageLoadUnitCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsLoadUnitActionPayload.DamageAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await RespondAsync(command, "wms.messages.load_unit_damaged", "Load unit marked damaged", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reopens a load unit.</summary>
    /// <param name="id">The load unit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed load unit.</returns>
    [HttpPost("reopen", Name = "wms.load-units.reopen")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LoadUnitDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Reopen(Guid id, CancellationToken cancellationToken) =>
        RespondAsync(new ReopenLoadUnitCommand(id), "wms.messages.load_unit_reopened", "Load unit reopened", cancellationToken);

    /// <summary>Splits a load unit.</summary>
    /// <param name="id">The load unit.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed load unit.</returns>
    [HttpPost("split", Name = "wms.load-units.split")]
    [ModuleAccess(WmsModule.Key, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LoadUnitDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Split(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SplitLoadUnitCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WmsLoadUnitActionPayload.SplitAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var unit = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("wms.messages.load_unit_split", "Load unit split", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(unit, message));
    }

    private async Task<IActionResult> RespondAsync(IRequest<LoadUnitDto> request, string key, string fallback, CancellationToken cancellationToken)
    {
        var unit = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(unit, message));
    }
}
