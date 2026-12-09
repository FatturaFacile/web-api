// <copyright file="AdventureParksSlotsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AdventureParks;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Application.AdventureParks.Slots;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The recurring slot templates of the park and their availability on a day.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/adventure-parks/slots")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AdventureParksSlotsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the slot templates.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The slots by start time.</returns>
    [HttpGet("", Name = "adventure-parks.slots.index")]
    [ModuleAccess(AdventureParksModule.Name)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SlotDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        await LoadedAsync(await mediator.Send(new ListSlotsQuery(), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Creates a slot template.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The slot.</returns>
    [HttpPost("", Name = "adventure-parks.slots.store")]
    [ModuleAccess(AdventureParksModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AdventureParksModule.Manage, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SlotDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateSlotCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AdventureParksTicketPayload.CreateSlotAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var slot = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("adventure_parks.messages.saved", "Data saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(slot, message));
    }

    /// <summary>Gets the slots of a day with the harness stock of each size.</summary>
    /// <param name="date">The day, today when omitted.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The availability of the day.</returns>
    [HttpGet("availability", Name = "adventure-parks.slots.availability")]
    [ModuleAccess(AdventureParksModule.Name)]
    [ProducesResponseType<ApiResponse<AvailabilityDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Availability([FromQuery] string? date, CancellationToken cancellationToken) =>
        await LoadedAsync(await mediator.Send(new GetSlotAvailabilityQuery(date), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Changes a slot template.</summary>
    /// <param name="id">The slot.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed slot.</returns>
    [HttpPut("{id:guid}", Name = "adventure-parks.slots.update")]
    [ModuleAccess(AdventureParksModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AdventureParksModule.Manage, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SlotDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateSlotCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AdventureParksTicketPayload.UpdateSlotAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var slot = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("adventure_parks.messages.saved", "Data saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(slot, message));
    }

    /// <summary>Deletes a slot template that has no open booking.</summary>
    /// <param name="id">The slot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty answer.</returns>
    [HttpDelete("{id:guid}", Name = "adventure-parks.slots.destroy")]
    [ModuleAccess(AdventureParksModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AdventureParksModule.Manage, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteSlotCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("adventure_parks.messages.deleted", "Item deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    private async Task<IActionResult> LoadedAsync<T>(T data, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync("adventure_parks.messages.loaded", "Park data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }
}
