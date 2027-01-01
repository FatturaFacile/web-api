// <copyright file="CrmLeadsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Crm.Leads;
using FatturaFacile.Application.Crm.Opportunities;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Leads: capture, qualification and conversion.</summary>
/// <param name="mediator">The request sender.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/crm")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CrmLeadsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "crm";

    /// <summary>Lists the leads.</summary>
    /// <param name="status">The status.</param>
    /// <param name="rating">The rating.</param>
    /// <param name="country">The country.</param>
    /// <param name="search">The search.</param>
    /// <param name="assignedUserId">The assigned user id.</param>
    /// <param name="source">The source.</param>
    /// <param name="minScore">The min score.</param>
    /// <param name="sort">The sort.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("leads")]
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The query string filters.")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListLeads([FromQuery] string? status, [FromQuery] string? rating, [FromQuery] string? country, [FromQuery] string? search, [FromQuery(Name = "assigned_user_id")] Guid? assignedUserId, [FromQuery] string? source, [FromQuery(Name = "min_score")] int? minScore, [FromQuery] string? sort, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmLeadsQuery(GridRequestReader.Read(Request.Query), status, rating, country, search, assignedUserId, source, minScore, sort), cancellationToken).ConfigureAwait(false);
        return await RespondAsync(result, "lead", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads a lead.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("leads/{id:guid}")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ShowLead(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCrmLeadQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", "lead", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates a lead.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("leads")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> StoreLead([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmLeadCommand>(body) with { Id = null }, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", "lead", cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/leads/{result.Id}", ApiResponse.Success(result, message));
    }

    /// <summary>Updates a lead.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("leads/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateLead(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmLeadCommand>(body) with { Id = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", "lead", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a lead.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("leads/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DestroyLead(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCrmLeadCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Qualifies a lead.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("leads/{id:guid}/qualify")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> QualifyLead(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new QualifyCrmLeadCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", "lead", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Disqualifies a lead.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("leads/{id:guid}/disqualify")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> DisqualifyLead(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<DisqualifyCrmLeadCommand>(body) with { Id = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", "lead", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Converts a lead into a contact, an account and a deal.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("leads/{id:guid}/convert")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ConvertLead(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<ConvertCrmLeadCommand>(body) with { Id = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", "lead", cancellationToken).ConfigureAwait(false);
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
