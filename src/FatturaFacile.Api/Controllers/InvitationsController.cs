// <copyright file="InvitationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Iam.Invitations;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Tenant invitations seen by the invitee: preview and acceptance of an invitation link (anonymous; an invitee who
/// already has an account must be signed in to accept).
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth/invitations")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
public sealed class InvitationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Shows a pending invitation.
    /// </summary>
    /// <param name="token">The opaque token of the invitation link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The preview.</returns>
    [HttpGet("{token}", Name = "auth.invitations.show")]
    [ProducesResponseType<ApiResponse<InvitationPreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(string token, CancellationToken cancellationToken)
    {
        var preview = await mediator.Send(new PreviewInvitationQuery(token), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(preview, await messages.TranslateAsync("iam.invitations.retrieved", "Invitation retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Accepts a pending invitation.
    /// </summary>
    /// <param name="token">The opaque token of the invitation link.</param>
    /// <param name="request">The account data of a new invitee.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The joined tenant and the account.</returns>
    [HttpPost("{token}/accept", Name = "auth.invitations.accept")]
    [ProducesResponseType<ApiResponse<InvitationAcceptedDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Accept(string token, [FromBody] AcceptInvitationRequest request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new AcceptInvitationCommand(token, request.Name, request.Password, request.PasswordConfirmation), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await messages.TranslateAsync("iam.invitations.accepted", "Invitation accepted", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// The body of the acceptance (all fields are optional).
    /// </summary>
    /// <param name="Name">The display name of a new account.</param>
    /// <param name="Password">The password of a new account.</param>
    /// <param name="PasswordConfirmation">The confirmation of the password.</param>
    public readonly record struct AcceptInvitationRequest(string? Name, string? Password, string? PasswordConfirmation);
}
