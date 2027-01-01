// <copyright file="CrmLeadActionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Crm.Leads;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>What can be done with a lead: behaviour, score, routing, merging and duplicates.</summary>
/// <param name="mediator">The request sender.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/crm")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CrmLeadActionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "crm";

    /// <summary>Lists the behaviour of a lead.</summary>
    /// <param name="id">The lead.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The events.</returns>
    [HttpGet("leads/{id:guid}/events")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListEvents(Guid id, CancellationToken cancellationToken) =>
        await RetrievedAsync(await mediator.Send(new ListCrmLeadEventsQuery(id), cancellationToken).ConfigureAwait(false), "lead_event", cancellationToken).ConfigureAwait(false);

    /// <summary>Records something a lead did.</summary>
    /// <param name="id">The lead.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 for a new event, 200 for a repeated one.</returns>
    [HttpPost("leads/{id:guid}/events")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> StoreEvent(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<AddCrmLeadEventCommand>(body) with { Id = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", "lead_event", cancellationToken).ConfigureAwait(false);
        var answer = ApiResponse.Success(result.Event, message);
        return result.Created ? Created($"/api/v1/crm/leads/{id}/events", answer) : Ok(answer);
    }

    /// <summary>Explains the score of a lead.</summary>
    /// <param name="id">The lead.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The explanation.</returns>
    [HttpGet("leads/{id:guid}/score")]
    [ModuleAccess(Module)]
    [ProducesResponseType<CrmScoreExplanationDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Score(Guid id, CancellationToken cancellationToken) =>
        Ok(await mediator.Send(new ExplainCrmLeadScoreQuery(id), cancellationToken).ConfigureAwait(false));

    /// <summary>Scores a lead again.</summary>
    /// <param name="id">The lead.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the lead.</returns>
    [HttpPost("leads/{id:guid}/rescore")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Rescore(Guid id, CancellationToken cancellationToken) =>
        await UpdatedAsync(await mediator.Send(new RescoreCrmLeadCommand(id), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Assigns a lead with the routing rules.</summary>
    /// <param name="id">The lead.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lead and the outcome.</returns>
    [HttpPost("leads/{id:guid}/route")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> RouteLead(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RouteCrmLeadCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", "lead", cancellationToken).ConfigureAwait(false);
        return Ok(new { success = true, message, data = result.Lead, routing = result.Routing });
    }

    /// <summary>Merges a duplicate into a lead.</summary>
    /// <param name="id">The surviving lead.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lead.</returns>
    [HttpPost("leads/{id:guid}/merge")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Merge(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<MergeCrmLeadsCommand>(body) with { Id = id }, cancellationToken).ConfigureAwait(false);
        return await UpdatedAsync(result, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Counts an email opening, a catalog download or a site visit.</summary>
    /// <param name="id">The lead.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the lead.</returns>
    [HttpPost("leads/{id:guid}/behavior")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Behavior(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<RecordCrmLeadBehaviorCommand>(body) with { Id = id }, cancellationToken).ConfigureAwait(false);
        return await UpdatedAsync(result, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Finds the leads that match some identifiers.</summary>
    /// <param name="email">The email.</param>
    /// <param name="phone">The phone.</param>
    /// <param name="companyName">The company name.</param>
    /// <param name="vatNumber">The VAT number.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The leads.</returns>
    [HttpGet("leads/duplicates")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> DetectDuplicates(
        [FromQuery] string? email,
        [FromQuery] string? phone,
        [FromQuery(Name = "company_name")] string? companyName,
        [FromQuery(Name = "vat_number")] string? vatNumber,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DetectCrmLeadDuplicatesQuery(email, phone, companyName, vatNumber), cancellationToken).ConfigureAwait(false);
        return await RetrievedAsync(result, "lead", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the duplicate candidates, or the contacts or leads that match or share identifiers.</summary>
    /// <param name="status">The state of the candidates.</param>
    /// <param name="leadId">The lead of the candidates.</param>
    /// <param name="matchType">The match type of the candidates.</param>
    /// <param name="entity">"contacts" or "leads".</param>
    /// <param name="vatNumber">The VAT number.</param>
    /// <param name="fiscalCode">The fiscal code.</param>
    /// <param name="email">The email.</param>
    /// <param name="phone">The phone.</param>
    /// <param name="page">The page.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The duplicates.</returns>
    [HttpGet("duplicates")]
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The query string filters.")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Duplicates(
        [FromQuery] string? status,
        [FromQuery(Name = "lead_id")] Guid? leadId,
        [FromQuery(Name = "match_type")] string? matchType,
        [FromQuery] string? entity,
        [FromQuery(Name = "vat_number")] string? vatNumber,
        [FromQuery(Name = "fiscal_code")] string? fiscalCode,
        [FromQuery] string? email,
        [FromQuery] string? phone,
        [FromQuery] int? page,
        CancellationToken cancellationToken)
    {
        var query = new GetCrmDuplicatesQuery
        {
            Status = status,
            LeadId = leadId,
            MatchType = matchType,
            Entity = entity,
            VatNumber = vatNumber,
            FiscalCode = fiscalCode,
            Email = email,
            Phone = phone,
            Page = page,
        };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.Candidates is { } candidates)
        {
            var message = await messages.ForResourceAsync("retrieved", "lead_duplicate", cancellationToken).ConfigureAwait(false);
            return Ok(ApiResponse.Paged(candidates, message));
        }

        return Ok(new { entity = result.Entity, mode = result.Mode, data = result.Groups });
    }

    /// <summary>Merges the two leads of a candidate.</summary>
    /// <param name="id">The candidate.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The survivor.</returns>
    [HttpPost("duplicates/{id:guid}/merge")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> MergeDuplicate(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<MergeCrmDuplicateCommand>(body) with { Id = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", "lead_duplicate", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Marks a candidate as not a duplicate.</summary>
    /// <param name="id">The candidate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the candidate.</returns>
    [HttpPost("duplicates/{id:guid}/dismiss")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> DismissDuplicate(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DismissCrmDuplicateCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", "lead_duplicate", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> RetrievedAsync<T>(T result, string resource, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(result, await messages.ForResourceAsync("retrieved", resource, cancellationToken).ConfigureAwait(false)));

    private async Task<IActionResult> UpdatedAsync(CrmLeadDto result, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(result, await messages.ForResourceAsync("updated", "lead", cancellationToken).ConfigureAwait(false)));
}
