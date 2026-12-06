// <copyright file="SessionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Iam.Sessions;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The sessions of the signed-in user: list and revoke. The "profile/sessions" routes are aliases of "auth/sessions".
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
[Produces("application/json")]
[Authorize]
public sealed class SessionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the active sessions of the signed-in user.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sessions.</returns>
    [HttpGet("auth/sessions", Name = "auth.sessions.index")]
    [HttpGet("profile/sessions", Name = "api.v1.iam.profile.sessions.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<UserSessionDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var sessions = await mediator.Send(new ListSessionsQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(sessions, await messages.TranslateAsync("iam.sessions.listed", "Sessions retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Revokes every session except the current one.
    /// </summary>
    /// <param name="request">The current password.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of sessions revoked.</returns>
    [HttpPost("auth/sessions/revoke-others", Name = "auth.sessions.revoke-others")]
    [EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
    [ProducesResponseType<ApiResponse<TwoFactorController.RevokedCountDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RevokeOthers([FromBody] TwoFactorController.PasswordConfirmationRequest request, CancellationToken cancellationToken)
    {
        var revoked = await mediator.Send(new RevokeOtherSessionsCommand(request.CurrentPassword), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(new TwoFactorController.RevokedCountDto(revoked), await messages.TranslateAsync("iam.sessions.others_revoked", "The other sessions were revoked.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Revokes one session of a kind ("session" or "token").
    /// </summary>
    /// <param name="kind">The kind of session.</param>
    /// <param name="id">The session identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("auth/sessions/{kind}/{id:guid}", Name = "auth.sessions.destroy")]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> Destroy(string kind, Guid id, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(kind);
        return RevokeAsync(id, kind, cancellationToken);
    }

    /// <summary>
    /// Revokes one session of any kind.
    /// </summary>
    /// <param name="id">The session identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("profile/sessions/{id:guid}", Name = "api.v1.iam.profile.sessions.destroy")]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> DestroyAny(Guid id, CancellationToken cancellationToken) => RevokeAsync(id, kind: null, cancellationToken);

    private async Task<IActionResult> RevokeAsync(Guid id, string? kind, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new RevokeSessionCommand(id, kind), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, await messages.TranslateAsync("iam.sessions.revoked", "Session revoked.", cancellationToken).ConfigureAwait(false)));
    }
}
