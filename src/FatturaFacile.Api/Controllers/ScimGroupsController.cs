// <copyright file="ScimGroupsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Scim;
using FatturaFacile.Application.Iam.Scim;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The SCIM 2.0 "Groups" endpoints: an identity provider group is a mapping to a tenant role and its members are the
/// tenant members holding that role. Authenticated with the SCIM bearer token of a tenant.
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/scim/v2/Groups")]
[AllowAnonymous]
[ScimAuthenticate]
[ScimErrors]
public sealed class ScimGroupsController(ISender mediator) : ScimControllerBase
{
    /// <summary>
    /// Lists the groups; supports the filter (displayName eq "x"), startIndex and count parameters.
    /// </summary>
    /// <param name="filter">The optional filter.</param>
    /// <param name="startIndex">The 1-based index of the first group.</param>
    /// <param name="count">The page size, at most 100.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A SCIM list response.</returns>
    [HttpGet(Name = "scim.groups.index")]
    public async Task<IActionResult> Index([FromQuery] string? filter, [FromQuery] int startIndex = 1, [FromQuery] int count = ScimListUsersQuery.MaxPageSize, CancellationToken cancellationToken = default)
    {
        var page = await mediator.Send(new ScimListGroupsQuery(filter, startIndex, count), cancellationToken).ConfigureAwait(false);
        return Scim(StatusCodes.Status200OK, ScimWire.List([.. page.Items.Select(Document)], page.Total, page.StartIndex));
    }

    /// <summary>
    /// Creates a group (201), or answers 409 when the name is already mapped.
    /// </summary>
    /// <param name="body">The SCIM group document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created group.</returns>
    [HttpPost(Name = "scim.groups.store")]
    public async Task<IActionResult> Store([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var command = new ScimCreateGroupCommand(ScimWire.Text(body, "displayName"), ScimWire.ReadMembers(body));
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        if (result.Resource is not { } group)
        {
            return Scim(StatusCodes.Status409Conflict, ScimWire.Error(StatusCodes.Status409Conflict, ScimCreateGroupCommandHandler.AlreadyExists, "uniqueness"));
        }

        Response.Headers.Location = Location(group.Id);
        return Scim(StatusCodes.Status201Created, Document(group));
    }

    /// <summary>
    /// Reads a group.
    /// </summary>
    /// <param name="id">The group identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The group.</returns>
    [HttpGet("{id:guid}", Name = "scim.groups.show")]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var group = await mediator.Send(new ScimGetGroupQuery(id), cancellationToken).ConfigureAwait(false);
        return Scim(StatusCodes.Status200OK, Document(group));
    }

    /// <summary>
    /// Replaces the members of a group.
    /// </summary>
    /// <param name="id">The group identifier.</param>
    /// <param name="body">The SCIM group document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The group.</returns>
    [HttpPut("{id:guid}", Name = "scim.groups.replace")]
    public async Task<IActionResult> Replace(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var group = await mediator.Send(new ScimReplaceGroupCommand(id, ScimWire.ReadMembers(body)), cancellationToken).ConfigureAwait(false);
        return Scim(StatusCodes.Status200OK, Document(group));
    }

    /// <summary>
    /// Adds, removes or replaces members of a group.
    /// </summary>
    /// <param name="id">The group identifier.</param>
    /// <param name="body">The SCIM PatchOp document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The group.</returns>
    [HttpPatch("{id:guid}", Name = "scim.groups.update")]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var group = await mediator.Send(new ScimPatchGroupCommand(id, ScimWire.ReadOperations(body)), cancellationToken).ConfigureAwait(false);
        return Scim(StatusCodes.Status200OK, Document(group));
    }

    /// <summary>
    /// Removes a group mapping (204).
    /// </summary>
    /// <param name="id">The group identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id:guid}", Name = "scim.groups.destroy")]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new ScimDeleteGroupCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    private string Location(Guid id) => $"{BaseUrl}/Groups/{id:D}";

    private IReadOnlyDictionary<string, object?> Document(ScimGroupResource group) => ScimWire.Group(group, Location(group.Id), BaseUrl + "/Users");
}
