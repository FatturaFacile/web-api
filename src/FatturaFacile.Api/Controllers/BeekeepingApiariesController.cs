// <copyright file="BeekeepingApiariesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Beekeeping;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Beekeeping;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Beekeeping reference data and apiaries.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/beekeeping")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BeekeepingApiariesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module code of beekeeping.</summary>
    public const string Module = "beekeeping";

    /// <summary>Returns the enumerations and statutory parameters of the module.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reference data.</returns>
    [HttpGet("lookups", Name = "beekeeping.lookups")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<BeekeepingLookupsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Lookups(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetBeekeepingLookupsQuery(), cancellationToken).ConfigureAwait(false)));

    /// <summary>Lists the apiaries with their number of hives.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The apiaries.</returns>
    [HttpGet("apiaries", Name = "beekeeping.apiaries.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ApiaryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListApiariesQuery(), cancellationToken).ConfigureAwait(false)));

    /// <summary>Returns one apiary.</summary>
    /// <param name="id">The apiary.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requested apiary.</returns>
    [HttpGet("apiaries/{id:guid}", Name = "beekeeping.apiaries.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ApiaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetApiaryQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Registers an apiary.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created apiary.</returns>
    [HttpPost("apiaries", Name = "beekeeping.apiaries.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ApiaryDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(
        [FromBody] JsonElement body,
        [FromServices] IValidator<SaveApiaryCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await BeekeepingPayload.ApiaryAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("beekeeping.message.saved", "Data saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Updates an apiary.</summary>
    /// <param name="id">The apiary.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated apiary.</returns>
    [HttpPut("apiaries/{id:guid}", Name = "beekeeping.apiaries.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ApiaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<SaveApiaryCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await BeekeepingPayload.ApiaryAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("beekeeping.message.saved", "Data saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes an apiary without hives.</summary>
    /// <param name="id">The apiary.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The confirmation.</returns>
    [HttpDelete("apiaries/{id:guid}", Name = "beekeeping.apiaries.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteApiaryCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("beekeeping.message.deleted", "Item deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
