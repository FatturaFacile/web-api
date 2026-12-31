// <copyright file="IdentityImpersonationController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Idempotency;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Security;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Iam.Impersonation;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>Support impersonation of a member by an owner.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/settings/users/{user:guid}/impersonate")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
public sealed class IdentityImpersonationController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Starts a time-limited, audited session as the member. With "useCookies" the token is set as an HttpOnly cookie next to the
    /// session of the owner and left out of the answer.
    /// </summary>
    /// <param name="user">The member.</param>
    /// <param name="input">The body.</param>
    /// <param name="useCookies">Whether the browser of the caller switches to the member.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The access token and its end.</returns>
    [HttpPost(Name = "api.v1.iam.users.impersonate")]
    [EnableRateLimiting(Hosting.RateLimitingSettings.SensitiveSystemPolicy)]
    [RedactStoredResponse("token")]
    [ProducesResponseType<ApiResponse<ImpersonationGrantDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Start(Guid user, StartImpersonationInput input, [FromQuery] bool useCookies, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new StartImpersonationCommand(user, input), cancellationToken).ConfigureAwait(false);
        if (useCookies && result.Token is { } token)
        {
            ImpersonationCookie.Issue(HttpContext, token, result.ExpiresAt);
            result = result with { Token = null };
        }

        var message = await messages.TranslateAsync("iam.impersonation.started", "Impersonation started.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Ends the impersonations the caller opened on the member.</summary>
    /// <param name="user">The member.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of sessions closed.</returns>
    [HttpDelete(Name = "api.v1.iam.users.impersonate.end")]
    [ProducesResponseType<ApiResponse<int>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> End(Guid user, CancellationToken cancellationToken)
    {
        var closed = await mediator.Send(new EndImpersonationCommand(user), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("iam.impersonation.ended", "Impersonation ended.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(closed, message));
    }
}
