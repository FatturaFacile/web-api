// <copyright file="BondedWarehousesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.BondedWarehouses;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.BondedWarehouses;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Overview of the bonded warehouses and their customs or IVA warehouse authorizations.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/bonded-warehouses")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BondedWarehousesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module of the permission matrix.</summary>
    public const string Module = "bonded_warehouses";

    /// <summary>Guarantee monitor, expiring authorizations, lot counts and AEO score.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("dashboard", Name = "bonded-warehouses.dashboard")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<BondedDashboardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetBondedDashboardQuery(), cancellationToken).ConfigureAwait(false)));

    /// <summary>The codes of the module.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("reference", Name = "bonded-warehouses.reference")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<BondedReferenceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Reference(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetBondedReferenceQuery(), cancellationToken).ConfigureAwait(false)));

    /// <summary>Lists the authorizations.</summary>
    /// <param name="regimeType">Regime filter.</param>
    /// <param name="aeoStatus">AEO filter.</param>
    /// <param name="isActive">Active filter.</param>
    /// <param name="search">Text in the codes and references.</param>
    /// <param name="page">The page, from 1.</param>
    /// <param name="perPage">The page size, at most 100.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("authorizations", Name = "bonded-warehouses.authorizations.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AuthorizationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Authorizations(
        [FromQuery(Name = "regime_type")] string? regimeType,
        [FromQuery(Name = "aeo_status")] string? aeoStatus,
        [FromQuery(Name = "is_active")] string? isActive,
        [FromQuery] string? search,
        [FromQuery] string? page,
        [FromQuery(Name = "per_page")] string? perPage,
        CancellationToken cancellationToken)
    {
        var query = new ListAuthorizationsQuery(
            regimeType,
            aeoStatus,
            BondedWarehousesQuery.Flag(isActive),
            search,
            BondedWarehousesQuery.Page(page),
            BondedWarehousesQuery.PerPage(perPage));
        return Ok(ApiResponse.Paged(await mediator.Send(query, cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Registers an authorization. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("authorizations", Name = "bonded-warehouses.authorizations.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AuthorizationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(
        [FromBody] JsonElement body,
        [FromServices] IValidator<SaveAuthorizationCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await BondedWarehousesPayload.AuthorizationAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bondedWarehouses.message.authorizationSaved", "The warehouse authorization was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>One authorization.</summary>
    /// <param name="id">The authorization.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("authorizations/{id:guid}", Name = "bonded-warehouses.authorizations.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<AuthorizationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetAuthorizationQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Changes an authorization or its guarantee ceiling.</summary>
    /// <param name="id">The authorization.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("authorizations/{id:guid}", Name = "bonded-warehouses.authorizations.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AuthorizationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<SaveAuthorizationCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await BondedWarehousesPayload.AuthorizationAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bondedWarehouses.message.authorizationSaved", "The warehouse authorization was saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes an authorization without lots or engaged guarantee.</summary>
    /// <param name="id">The authorization.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpDelete("authorizations/{id:guid}", Name = "bonded-warehouses.authorizations.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteAuthorizationCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bondedWarehouses.message.authorizationDeleted", "The warehouse authorization was deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
