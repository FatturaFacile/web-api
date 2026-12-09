// <copyright file="AdventureParksWorkshopsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AdventureParks;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Application.AdventureParks.Workshops;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The workshop catalogue of the educational farm.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/adventure-parks/workshops")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AdventureParksWorkshopsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the workshops.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The workshops by code.</returns>
    [HttpGet("", Name = "adventure-parks.workshops.index")]
    [ModuleAccess(AdventureParksModule.Name)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorkshopDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var workshops = await mediator.Send(new ListWorkshopsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("adventure_parks.messages.loaded", "Park data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(workshops, message));
    }

    /// <summary>Creates a workshop.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The workshop.</returns>
    [HttpPost("", Name = "adventure-parks.workshops.store")]
    [ModuleAccess(AdventureParksModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AdventureParksModule.Manage, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WorkshopDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateWorkshopCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AdventureParksPayload.CreateWorkshopAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var workshop = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("adventure_parks.messages.saved", "Data saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(workshop, message));
    }

    /// <summary>Changes a workshop; a standard one gets the own copy of the company.</summary>
    /// <param name="id">The workshop.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The workshop of the company.</returns>
    [HttpPut("{id:guid}", Name = "adventure-parks.workshops.update")]
    [ModuleAccess(AdventureParksModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AdventureParksModule.Manage, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WorkshopDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateWorkshopCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AdventureParksPayload.UpdateWorkshopAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var workshop = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("adventure_parks.messages.saved", "Data saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(workshop, message));
    }

    /// <summary>Deletes a workshop of the company that no booking uses.</summary>
    /// <param name="id">The workshop.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty answer.</returns>
    [HttpDelete("{id:guid}", Name = "adventure-parks.workshops.destroy")]
    [ModuleAccess(AdventureParksModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AdventureParksModule.Manage, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteWorkshopCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("adventure_parks.messages.deleted", "Item deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
