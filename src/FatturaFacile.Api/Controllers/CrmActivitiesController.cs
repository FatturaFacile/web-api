// <copyright file="CrmActivitiesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Crm.Activities;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Activities, timelines and the interactions of contacts.</summary>
/// <param name="mediator">The request sender.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/crm")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CrmActivitiesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "crm";

    /// <summary>Lists the activities.</summary>
    /// <param name="type">The type.</param>
    /// <param name="status">The status.</param>
    /// <param name="assignedUserId">The assigned user id.</param>
    /// <param name="relatedType">The related type.</param>
    /// <param name="relatedId">The related id.</param>
    /// <param name="overdue">The overdue.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("activities")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListActivities([FromQuery] string? type, [FromQuery] string? status, [FromQuery(Name = "assigned_user_id")] string? assignedUserId, [FromQuery(Name = "related_type")] string? relatedType, [FromQuery(Name = "related_id")] Guid? relatedId, [FromQuery] string? overdue, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmActivitiesQuery(GridRequestReader.Read(Request.Query), type, status, assignedUserId, relatedType, relatedId, IsSet(overdue)), cancellationToken).ConfigureAwait(false);
        return await RespondAsync(result, "activity", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads the timeline of a record.</summary>
    /// <param name="relatedType">The related type.</param>
    /// <param name="relatedId">The related id.</param>
    /// <param name="includeRelated">The include related.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("activities/timeline")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Timeline([FromQuery(Name = "related_type")] string? relatedType, [FromQuery(Name = "related_id")] Guid? relatedId, [FromQuery(Name = "include_related")] string? includeRelated, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCrmTimelineQuery(relatedType, relatedId, IsSet(includeRelated)), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", "activity", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reads an activity.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("activities/{id:guid}")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ShowActivity(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCrmActivityQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", "activity", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Logs an activity.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("activities")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> StoreActivity([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<CreateCrmActivityCommand>(body), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", "activity", cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/activities/{result.Id}", ApiResponse.Success(result, message));
    }

    /// <summary>Updates an open activity.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("activities/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateActivity(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<UpdateCrmActivityCommand>(body) with { Id = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", "activity", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Completes an activity.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("activities/{id:guid}/complete")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> CompleteActivity(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<CompleteCrmActivityCommand>(body) with { Id = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", "activity", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the interactions of a contact.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="type">The type.</param>
    /// <param name="updatedSince">The updated since.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The per page.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("contacts/{id:guid}/interactions")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListInteractions(Guid id, [FromQuery] string? type, [FromQuery(Name = "updated_since")] DateTime? updatedSince, [FromQuery] int? page, [FromQuery(Name = "per_page")] int? perPage, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmInteractionsQuery(id, type, updatedSince, page ?? 1, perPage ?? 25), cancellationToken).ConfigureAwait(false);
        return Ok(result);
    }

    /// <summary>Records an interaction with a contact.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("contacts/{id:guid}/interactions")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> StoreInteraction(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<CreateCrmInteractionCommand>(body) with { ContactId = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", "activity", cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/activities/{result.Id}", ApiResponse.Success(result, message));
    }

    private static bool IsSet(string? flag) =>
        string.Equals(flag, "1", StringComparison.Ordinal) || string.Equals(flag, "true", StringComparison.Ordinal);

    private async Task<IActionResult> RespondAsync<T>(GridResult<T> result, string resource, CancellationToken cancellationToken)
    {
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.ForResourceAsync("retrieved", resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
