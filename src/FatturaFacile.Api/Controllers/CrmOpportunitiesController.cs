// <copyright file="CrmOpportunitiesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Crm.Opportunities;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Opportunities: stages, board, history, quote and project.</summary>
/// <param name="mediator">The request sender.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/crm")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CrmOpportunitiesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "crm";

    /// <summary>Lists the deals.</summary>
    /// <param name="[FromQuery(Name">The from query name.</param>
    /// <param name="[FromQuery(Name">The from query name.</param>
    /// <param name="status">The status.</param>
    /// <param name="[FromQuery(Name">The from query name.</param>
    /// <param name="[FromQuery(Name">The from query name.</param>
    /// <param name="search">The search.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("opportunities")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListOpportunities([FromQuery(Name = "pipeline_id")] Guid? pipelineId = null, [FromQuery(Name = "owner_user_id")] Guid? ownerUserId = null, [FromQuery] string? status = null, [FromQuery(Name = "forecast_category")] string? forecastCategory = null, [FromQuery(Name = "stage_code")] string? stageCode = null, [FromQuery] string? search = null, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmOpportunitiesQuery(GridRequestReader.Read(Request.Query), pipelineId, ownerUserId, status, forecastCategory, stageCode, search), cancellationToken).ConfigureAwait(false);
        return await RespondAsync(result, "opportunity", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads a deal.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("opportunities/{id:guid}")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ShowOpportunity(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCrmOpportunityQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", "opportunity", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates a deal.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("opportunities")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> StoreOpportunity([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<CreateCrmOpportunityCommand>(body), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", "opportunity", cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/opportunities/{result.Id}", ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a deal.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("opportunities/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DestroyOpportunity(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCrmOpportunityCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Moves a deal to a stage by code.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("opportunities/{id:guid}/stage")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ChangeStage(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<ChangeCrmOpportunityStageCommand>(body) with { Id = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", "opportunity", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Moves a deal on the board.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("opportunities/{id:guid}/move")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> MoveOpportunity(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<MoveCrmOpportunityCommand>(body) with { Id = id }, cancellationToken).ConfigureAwait(false);
        return Ok(result);
    }

    /// <summary>Writes the notes of a deal.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPatch("opportunities/{id:guid}/notes")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateNotes(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<UpdateCrmOpportunityNotesCommand>(body) with { Id = id }, cancellationToken).ConfigureAwait(false);
        return Ok(result);
    }

    /// <summary>Reads the stage history of a deal.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("opportunities/{id:guid}/history")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> History(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCrmOpportunityHistoryQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", "opportunity", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates the sales quote of a deal.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("opportunities/{id:guid}/quote")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> RequestQuote(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateCrmOpportunityQuoteCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", "opportunity", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates the project of a deal.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("opportunities/{id:guid}/project")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ConvertToProject(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ConvertCrmOpportunityToProjectCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", "opportunity", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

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
