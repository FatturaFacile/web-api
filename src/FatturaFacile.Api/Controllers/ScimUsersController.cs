// <copyright file="ScimUsersController.cs" company="Fattura Facile">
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
/// The SCIM 2.0 "Users" endpoints for identity providers. They authenticate with the SCIM bearer token of a tenant
/// (see the SCIM settings) and only ever see the members of that tenant.
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/scim/v2/Users")]
[AllowAnonymous]
[ScimAuthenticate]
[ScimErrors]
public sealed class ScimUsersController(ISender mediator) : ScimControllerBase
{
    /// <summary>
    /// Lists the users; supports the filter (userName eq "x"), startIndex and count parameters.
    /// </summary>
    /// <param name="filter">The optional filter.</param>
    /// <param name="startIndex">The 1-based index of the first user.</param>
    /// <param name="count">The page size, at most 100.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A SCIM list response.</returns>
    [HttpGet(Name = "scim.users.index")]
    public async Task<IActionResult> Index([FromQuery] string? filter, [FromQuery] int startIndex = 1, [FromQuery] int count = ScimListUsersQuery.MaxPageSize, CancellationToken cancellationToken = default)
    {
        var page = await mediator.Send(new ScimListUsersQuery(filter, startIndex, count), cancellationToken).ConfigureAwait(false);
        return Scim(StatusCodes.Status200OK, ScimWire.List([.. page.Items.Select(Document)], page.Total, page.StartIndex));
    }

    /// <summary>
    /// Creates a user (201), or answers 409 when the user name already is a member.
    /// </summary>
    /// <param name="body">The SCIM user document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created user.</returns>
    [HttpPost(Name = "scim.users.store")]
    public async Task<IActionResult> Store([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ScimCreateUserCommand(ScimWire.ReadUser(body)), cancellationToken).ConfigureAwait(false);
        if (result.Resource is not { } user)
        {
            return Scim(StatusCodes.Status409Conflict, ScimWire.Error(StatusCodes.Status409Conflict, ScimCreateUserCommandHandler.AlreadyExists, "uniqueness"));
        }

        Response.Headers.Location = Location(user.Id);
        return Scim(StatusCodes.Status201Created, Document(user));
    }

    /// <summary>
    /// Reads a user.
    /// </summary>
    /// <param name="id">The account identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The user.</returns>
    [HttpGet("{id:guid}", Name = "scim.users.show")]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var user = await mediator.Send(new ScimGetUserQuery(id), cancellationToken).ConfigureAwait(false);
        return Scim(StatusCodes.Status200OK, Document(user));
    }

    /// <summary>
    /// Replaces a user; "active: false" suspends the membership.
    /// </summary>
    /// <param name="id">The account identifier.</param>
    /// <param name="body">The SCIM user document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The user.</returns>
    [HttpPut("{id:guid}", Name = "scim.users.replace")]
    public async Task<IActionResult> Replace(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var user = await mediator.Send(new ScimReplaceUserCommand(id, ScimWire.ReadUser(body)), cancellationToken).ConfigureAwait(false);
        return Scim(StatusCodes.Status200OK, Document(user));
    }

    /// <summary>
    /// Patches a user (typically the "active" attribute).
    /// </summary>
    /// <param name="id">The account identifier.</param>
    /// <param name="body">The SCIM PatchOp document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The user.</returns>
    [HttpPatch("{id:guid}", Name = "scim.users.update")]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var user = await mediator.Send(new ScimPatchUserCommand(id, ScimWire.ReadOperations(body)), cancellationToken).ConfigureAwait(false);
        return Scim(StatusCodes.Status200OK, Document(user));
    }

    /// <summary>
    /// Removes the membership of a user (204); the account is kept.
    /// </summary>
    /// <param name="id">The account identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id:guid}", Name = "scim.users.destroy")]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new ScimDeleteUserCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    private string Location(Guid id) => $"{BaseUrl}/Users/{id:D}";

    private IReadOnlyDictionary<string, object?> Document(ScimUserResource user) => ScimWire.User(user, Location(user.Id));
}
