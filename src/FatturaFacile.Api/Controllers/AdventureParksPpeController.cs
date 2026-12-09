// <copyright file="AdventureParksPpeController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AdventureParks;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Application.AdventureParks.Ppe;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The personal protective equipment register (UNI EN 365): items, batches, inspections and expiry alerts.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/adventure-parks/ppe")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AdventureParksPpeController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the items.</summary>
    /// <param name="category">Only this category.</param>
    /// <param name="size">Only this size.</param>
    /// <param name="status">Only this status.</param>
    /// <param name="search">A text of the serial code, brand, model or batch number.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The items by serial code.</returns>
    [HttpGet("", Name = "adventure-parks.ppe.index")]
    [ModuleAccess(AdventureParksModule.Name)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PpeDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery] string? category,
        [FromQuery] string? size,
        [FromQuery] string? status,
        [FromQuery] string? search,
        CancellationToken cancellationToken) =>
        await LoadedAsync(await mediator.Send(new ListPpeQuery(category, size, status, search), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Registers an item.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The item.</returns>
    [HttpPost("", Name = "adventure-parks.ppe.store")]
    [ModuleAccess(AdventureParksModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AdventureParksModule.Manage, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PpeDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreatePpeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AdventureParksPayload.CreatePpeAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var item = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedWithAsync(item, "adventure_parks.messages.saved", "Data saved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Registers a batch of identical items with sequential serial codes.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The items.</returns>
    [HttpPost("batch", Name = "adventure-parks.ppe.batch")]
    [ModuleAccess(AdventureParksModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AdventureParksModule.Manage, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PpeDto>>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Batch([FromBody] JsonElement body, [FromServices] IValidator<CreatePpeBatchCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AdventureParksPayload.CreatePpeBatchAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var items = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedWithAsync(items, "adventure_parks.messages.saved", "Data saved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Gets the lifespan and EN 365 inspection alerts.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The alerts.</returns>
    [HttpGet("alerts", Name = "adventure-parks.ppe.alerts")]
    [ModuleAccess(AdventureParksModule.Name)]
    [ProducesResponseType<ApiResponse<PpeAlertsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Alerts(CancellationToken cancellationToken) =>
        await LoadedAsync(await mediator.Send(new GetPpeAlertsQuery(), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Gets an item.</summary>
    /// <param name="id">The item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requested item.</returns>
    [HttpGet("{id:guid}", Name = "adventure-parks.ppe.show")]
    [ModuleAccess(AdventureParksModule.Name)]
    [ProducesResponseType<ApiResponse<PpeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        await LoadedAsync(await mediator.Send(new GetPpeQuery(id), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Changes an item.</summary>
    /// <param name="id">The item.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed item.</returns>
    [HttpPut("{id:guid}", Name = "adventure-parks.ppe.update")]
    [ModuleAccess(AdventureParksModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AdventureParksModule.Manage, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PpeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdatePpeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AdventureParksPayload.UpdatePpeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var item = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("adventure_parks.messages.saved", "Data saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(item, message));
    }

    /// <summary>Deletes an item that is not out with a visitor.</summary>
    /// <param name="id">The item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty answer.</returns>
    [HttpDelete("{id:guid}", Name = "adventure-parks.ppe.destroy")]
    [ModuleAccess(AdventureParksModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AdventureParksModule.Manage, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeletePpeCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("adventure_parks.messages.deleted", "Item deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>Gets the inspection history of an item.</summary>
    /// <param name="id">The item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The inspections, newest first.</returns>
    [HttpGet("{id:guid}/inspections", Name = "adventure-parks.ppe.inspections.index")]
    [ModuleAccess(AdventureParksModule.Name)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PpeInspectionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Inspections(Guid id, CancellationToken cancellationToken) =>
        await LoadedAsync(await mediator.Send(new ListPpeInspectionsQuery(id), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Records an inspection and applies it to the item.</summary>
    /// <param name="id">The item.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The inspection.</returns>
    [HttpPost("{id:guid}/inspections", Name = "adventure-parks.ppe.inspections.store")]
    [ModuleAccess(AdventureParksModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PpeInspectionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreInspection(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RecordPpeInspectionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AdventureParksPayload.InspectionAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var inspection = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedWithAsync(inspection, "adventure_parks.messages.inspection_recorded", "Inspection recorded.", cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> LoadedAsync<T>(T data, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync("adventure_parks.messages.loaded", "Park data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }

    private async Task<IActionResult> CreatedWithAsync<T>(T data, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(data, message));
    }
}
