// <copyright file="CrmMarketingController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Crm.Campaigns;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Crm.Consents;
using FatturaFacile.Application.Crm.Merges;
using FatturaFacile.Application.Crm.Segments;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>CRM campaigns, segments, consents and contact merges.</summary>
/// <param name="mediator">The request sender.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/crm")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CrmMarketingController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "crm";
    private const string Campaign = "campaign";
    private const string Member = "campaign_member";
    private const string Segment = "segment";

    /// <summary>Lists the campaigns.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of campaigns.</returns>
    [HttpGet("campaigns")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListCampaigns(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmCampaignsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return await PageAsync(result, Campaign, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads a campaign.</summary>
    /// <param name="id">The campaign.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored campaign.</returns>
    [HttpGet("campaigns/{id:guid}")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ShowCampaign(Guid id, CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new GetCrmCampaignQuery(id), cancellationToken).ConfigureAwait(false), "retrieved", Campaign, cancellationToken).ConfigureAwait(false);

    /// <summary>Creates a campaign.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The campaign.</returns>
    [HttpPost("campaigns")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> StoreCampaign([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<CreateCrmCampaignCommand>(body), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Campaign, cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/campaigns/{result.Id}", ApiResponse.Success(result, message));
    }

    /// <summary>Reads the return of a campaign.</summary>
    /// <param name="id">The campaign.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures.</returns>
    [HttpGet("campaigns/{id:guid}/roi")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> CampaignRoi(Guid id, CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new GetCrmCampaignRoiQuery(id), cancellationToken).ConfigureAwait(false), "retrieved", Campaign, cancellationToken).ConfigureAwait(false);

    /// <summary>Lists the members of a campaign.</summary>
    /// <param name="id">The campaign.</param>
    /// <param name="status">The delivery status.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of members.</returns>
    [HttpGet("campaigns/{id:guid}/members")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListMembers(Guid id, [FromQuery] string? status, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmCampaignMembersQuery(id, GridRequestReader.Read(Request.Query), status), cancellationToken).ConfigureAwait(false);
        return await PageAsync(result, Member, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Adds a contact, a lead or a segment to a campaign.</summary>
    /// <param name="id">The campaign.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    [HttpPost("campaigns/{id:guid}/members")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> AddMembers(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<AddCrmCampaignMembersCommand>(body) with { CampaignId = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Member, cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/campaigns/{id}/members", ApiResponse.Success(result, message));
    }

    /// <summary>Removes a member.</summary>
    /// <param name="id">The campaign.</param>
    /// <param name="memberId">The member.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204.</returns>
    [HttpDelete("campaigns/{id:guid}/members/{memberId:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> RemoveMember(Guid id, Guid memberId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new RemoveCrmCampaignMemberCommand(id, memberId), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>E-mails a campaign to the members who opted in.</summary>
    /// <param name="id">The campaign.</param>
    /// <param name="body">The subject and body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    [HttpPost("campaigns/{id:guid}/send")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> SendCampaign(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SendCrmCampaignCommand>(body) with { CampaignId = id }, cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "updated", Campaign, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the segments.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The segments.</returns>
    [HttpGet("segments")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListSegments(CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new ListCrmSegmentsQuery(), cancellationToken).ConfigureAwait(false), "retrieved", Segment, cancellationToken).ConfigureAwait(false);

    /// <summary>Reads a segment with its member count.</summary>
    /// <param name="id">The segment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored segment.</returns>
    [HttpGet("segments/{id:guid}")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ShowSegment(Guid id, CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new GetCrmSegmentQuery(id), cancellationToken).ConfigureAwait(false), "retrieved", Segment, cancellationToken).ConfigureAwait(false);

    /// <summary>Creates a segment.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The segment.</returns>
    [HttpPost("segments")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> StoreSegment([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmSegmentCommand>(body) with { Id = null }, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Segment, cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/segments/{result.Id}", ApiResponse.Success(result, message));
    }

    /// <summary>Changes a segment.</summary>
    /// <param name="id">The segment.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed segment.</returns>
    [HttpPut("segments/{id:guid}")]
    [HttpPatch("segments/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateSegment(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmSegmentCommand>(body) with { Id = id, Entity = null }, cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "updated", Segment, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes a segment.</summary>
    /// <param name="id">The segment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204.</returns>
    [HttpDelete("segments/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DestroySegment(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCrmSegmentCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Previews the current members of a segment.</summary>
    /// <param name="id">The segment.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of members.</returns>
    [HttpGet("segments/{id:guid}/members")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> SegmentMembers(Guid id, [FromQuery] int? page, [FromQuery(Name = "per_page")] int? perPage, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmSegmentMembersQuery(id, page ?? 1, perPage ?? 50), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", Segment, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result, message));
    }

    /// <summary>Reads the consents of a contact or lead.</summary>
    /// <param name="contactId">The contact.</param>
    /// <param name="leadId">The lead.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The effective state and the history.</returns>
    [HttpGet("consents")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListConsents([FromQuery(Name = "contact_id")] Guid? contactId, [FromQuery(Name = "lead_id")] Guid? leadId, CancellationToken cancellationToken) =>
        Ok(await mediator.Send(new ListCrmConsentsQuery(contactId, contactId is null ? leadId : null), cancellationToken).ConfigureAwait(false));

    /// <summary>Records a consent grant or withdrawal.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The record.</returns>
    [HttpPost("consents")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> StoreConsent([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var command = CrmBody.Read<RecordCrmConsentCommand>(body) with { IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/consents/{result.Id}", result);
    }

    /// <summary>Lists the contact merges.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of merges.</returns>
    [HttpGet("contact-merges")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListContactMerges(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmContactMergesQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return await PageAsync(result, "contact_merge", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Merges two contacts.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The merge.</returns>
    [HttpPost("contact-merges")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> MergeContacts([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<MergeCrmContactsCommand>(body), cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/contact-merges/{result.Id}", result);
    }

    private async Task<IActionResult> PageAsync<T>(GridResult<T> result, string resource, CancellationToken cancellationToken)
    {
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.ForResourceAsync("retrieved", resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    private async Task<IActionResult> AnswerAsync<T>(T result, string verb, string resource, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(result, await messages.ForResourceAsync(verb, resource, cancellationToken).ConfigureAwait(false)));
}
