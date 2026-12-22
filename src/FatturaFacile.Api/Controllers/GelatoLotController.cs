// <copyright file="GelatoLotController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.ArtisanalGelato;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ArtisanalGelato.Lots;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Pasteurization and churning lots, HACCP thermal logs and lot genealogy.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/gelato/lots")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class GelatoLotController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = GelatoCatalogController.Module;

    /// <summary>Lists pasteurization and churning lots, newest first.</summary>
    /// <param name="kind">Optional lot kind filter.</param>
    /// <param name="status">Optional lot status filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matching lots.</returns>
    [HttpGet("", Name = "gelato.lots.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<GelatoLotDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(
        [FromQuery] string? kind,
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListGelatoLotsQuery(kind, status), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("gelato.message.lots_listed", "Lots retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Starts a base or flavor lot and records its raw material / parent base consumptions.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The started lot.</returns>
    [HttpPost("", Name = "gelato.lots.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GelatoLotDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(
        [FromBody] JsonElement body,
        [FromServices] IValidator<StartGelatoLotCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ArtisanalGelatoPayload.StartLotAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("gelato.message.lot_started", "Lot started", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Completes an in-progress lot after verifying its HACCP curve passed.</summary>
    /// <param name="id">The lot identifier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The completed lot.</returns>
    [HttpPost("{id:guid}/complete", Name = "gelato.lots.complete")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GelatoLotDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Complete(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<CompleteGelatoLotCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ArtisanalGelatoPayload.CompleteLotAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("gelato.message.lot_completed", "Lot completed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Returns the genealogy (consumptions, ancestors, descendants) of a lot.</summary>
    /// <param name="id">The lot identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lot genealogy.</returns>
    [HttpGet("{id:guid}/genealogy", Name = "gelato.lots.genealogy")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<GelatoLotGenealogyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Genealogy(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetGelatoLotGenealogyQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("gelato.message.genealogy_loaded", "Lot genealogy retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Appends HACCP thermal readings to a lot and re-evaluates the thermal curve.</summary>
    /// <param name="id">The lot identifier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated lot with its HACCP verdict.</returns>
    [HttpPost("{id:guid}/haccp-readings", Name = "gelato.lots.haccp")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<GelatoLotDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Haccp(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<RecordGelatoHaccpReadingsCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ArtisanalGelatoPayload.HaccpAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("gelato.message.haccp_recorded", "Readings recorded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
