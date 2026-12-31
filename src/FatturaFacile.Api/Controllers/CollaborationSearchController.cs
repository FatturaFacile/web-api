// <copyright file="CollaborationSearchController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Collaboration;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Collaboration;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Global search over the key records and the members that can be mentioned.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(CollaborationRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CollaborationSearchController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Searches the records the member may read.</summary>
    /// <param name="q">The text, at least 2 characters.</param>
    /// <param name="types">Only these record types ("types[]").</param>
    /// <param name="plainTypes">Only these record types ("types").</param>
    /// <param name="limit">Hits per type, 1 to 10.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The hits.</returns>
    [HttpGet("search", Name = "collaboration.search")]
    [ModuleAccess(CollaborationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CollaborationSearchHitDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Search(
        [FromQuery] string? q,
        [FromQuery(Name = "types[]")] string[]? types,
        [FromQuery(Name = "types")] string[]? plainTypes,
        [FromQuery] int? limit,
        CancellationToken cancellationToken)
    {
        string[] selected = [.. types ?? [], .. plainTypes ?? []];
        var hits = await mediator.Send(new SearchCollaborationRecordsQuery(q, selected, limit), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("collaboration.messages.search_completed", "Search completed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(hits, message));
    }

    /// <summary>Lists the record types the member may search and comment.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The types.</returns>
    [HttpGet("record-types", Name = "collaboration.record-types")]
    [ModuleAccess(CollaborationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CollaborationRecordTypeDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> RecordTypes(CancellationToken cancellationToken)
    {
        var types = await mediator.Send(new ListCollaborationRecordTypesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("collaboration.messages.record_types_listed", "Record types loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(types, message));
    }

    /// <summary>Lists the members a comment can mention.</summary>
    /// <param name="q">Part of the name or e-mail address.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>At most 20 members.</returns>
    [HttpGet("mentionable-users", Name = "collaboration.mentionable-users")]
    [ModuleAccess(CollaborationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CollaborationMentionableUserDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> MentionableUsers([FromQuery] string? q, CancellationToken cancellationToken)
    {
        var users = await mediator.Send(new ListMentionableUsersQuery(q), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("collaboration.messages.users_listed", "Members loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(users, message));
    }
}
