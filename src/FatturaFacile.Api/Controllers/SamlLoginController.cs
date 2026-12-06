// <copyright file="SamlLoginController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Security;
using FatturaFacile.Application.Iam.Saml;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Infrastructure.Identity;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// SAML sign-in of the authentication module: start, assertion consumer service, service provider metadata and
/// single logout.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth/saml")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
public sealed class SamlLoginController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Starts the sign-in of a tenant.
    /// </summary>
    /// <param name="request">The tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identity provider redirect URL.</returns>
    [HttpPost("start", Name = "auth.saml.start")]
    [ProducesResponseType<ApiResponse<SamlStartDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Start([FromBody] StartRequest request, CancellationToken cancellationToken)
    {
        var start = await mediator.Send(new StartSamlLoginCommand(request.TenantId), cancellationToken).ConfigureAwait(false);
        Response.Headers.CacheControl = "no-store";
        return Ok(ApiResponse.Success(start, await messages.TranslateAsync("iam.saml.started", "SAML sign-in started.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// The assertion consumer service: the identity provider posts the SAML response here.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="samlResponse">The base64 response.</param>
    /// <param name="relayState">The relay state.</param>
    /// <param name="users">The user manager.</param>
    /// <param name="issuer">The sign-in issuer.</param>
    /// <param name="useCookies">The useCookies query flag ("true" for the session cookie).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The session (see <see cref="SignInIssuer"/>).</returns>
    [HttpPost("{tenantId:guid}/acs", Name = "auth.saml.acs")]
    [Consumes("application/x-www-form-urlencoded")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Acs(
        Guid tenantId,
        [FromForm(Name = "SAMLResponse")] string? samlResponse,
        [FromForm(Name = "RelayState")] string? relayState,
        [FromServices] UserManager<ApplicationUser> users,
        [FromServices] SignInIssuer issuer,
        [FromQuery] string? useCookies,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(users);
        ArgumentNullException.ThrowIfNull(issuer);
        return AcsCoreAsync(tenantId, samlResponse, relayState, users, issuer, bool.TryParse(useCookies, out var cookies) && cookies, cancellationToken);
    }

    /// <summary>
    /// The SAML metadata of this service for a tenant.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The XML document.</returns>
    [HttpGet("{tenantId:guid}/metadata", Name = "auth.saml.metadata")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Metadata(Guid tenantId, CancellationToken cancellationToken)
    {
        var xml = await mediator.Send(new GetSamlServiceProviderMetadataQuery(tenantId), cancellationToken).ConfigureAwait(false);
        return Content(xml, "application/samlmetadata+xml");
    }

    /// <summary>
    /// The single logout endpoint of this service.
    /// </summary>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpGet("{tenantId:guid}/slo", Name = "auth.saml.slo")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Logout(Guid tenantId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new HandleSamlLogoutQuery(tenantId), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    private async Task<IActionResult> AcsCoreAsync(Guid tenantId, string? samlResponse, string? relayState, UserManager<ApplicationUser> users, SignInIssuer issuer, bool useCookies, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CompleteSamlLoginCommand(tenantId, samlResponse, relayState), cancellationToken).ConfigureAwait(false);
        var user = await users.FindByIdAsync(result.UserId.ToString("D", CultureInfo.InvariantCulture)).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(ApplicationUser), result.UserId);
        Response.Headers.CacheControl = "no-store";
        return await issuer.IssueAsync(user, useCookies, "sso_saml").ConfigureAwait(false);
    }

    /// <summary>
    /// The body of "start".
    /// </summary>
    /// <param name="TenantId">The tenant.</param>
    public readonly record struct StartRequest(Guid? TenantId);
}
