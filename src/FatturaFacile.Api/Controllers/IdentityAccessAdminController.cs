// <copyright file="IdentityAccessAdminController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Iam.Roles;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Access review and administrative session revocation.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/settings")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
public sealed class IdentityAccessAdminController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists every member with roles, last activity and inactivity flag.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("access-review", Name = "api.v1.iam.access-review")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AccessReviewRowDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> AccessReview(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAccessReviewQuery(), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "iam.roles.access_review", "Access review loaded.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Ends every session of a member.</summary>
    /// <param name="user">The member.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("users/{user:guid}/revoke-sessions", Name = "api.v1.iam.users.revoke-sessions")]
    [ProducesResponseType<ApiResponse<int>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> RevokeSessions(Guid user, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RevokeUserSessionsCommand(user), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "iam.roles.sessions_revoked", "Sessions revoked.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> AnswerAsync<T>(T data, string key, string fallback, int status, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return StatusCode(status, ApiResponse.Success(data, message));
    }
}
