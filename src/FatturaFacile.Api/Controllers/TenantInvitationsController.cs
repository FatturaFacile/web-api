// <copyright file="TenantInvitationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Settings.Invitations;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Invitations to join the current company.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/settings/invitations")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TenantInvitationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "system";

    /// <summary>Lists the invitations, newest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invitations.</returns>
    [HttpGet(Name = "settings.invitations.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TenantInvitationDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var invitations = await mediator.Send(new ListTenantInvitationsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("settings.invitations.listed", "Invitations retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(invitations, message));
    }

    /// <summary>Invites an email address.</summary>
    /// <param name="command">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The invitation.</returns>
    [HttpPost(Name = "settings.invitations.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TenantInvitationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] CreateTenantInvitationCommand command, CancellationToken cancellationToken)
    {
        var invitation = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("settings.invitations.sent", "Invitation sent.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(invitation, message));
    }

    /// <summary>Sends an invitation again with a new link.</summary>
    /// <param name="id">The invitation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The renewed invitation.</returns>
    [HttpPost("{id:guid}/resend", Name = "settings.invitations.resend")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TenantInvitationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Resend(Guid id, CancellationToken cancellationToken)
    {
        var invitation = await mediator.Send(new ResendTenantInvitationCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("settings.invitations.resent", "Invitation sent again.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(invitation, message));
    }

    /// <summary>Revokes an invitation.</summary>
    /// <param name="id">The invitation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty result.</returns>
    [HttpDelete("{id:guid}", Name = "settings.invitations.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new RevokeTenantInvitationCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("settings.invitations.revoked", "Invitation revoked.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
