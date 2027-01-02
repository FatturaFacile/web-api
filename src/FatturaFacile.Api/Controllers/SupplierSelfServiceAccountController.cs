// <copyright file="SupplierSelfServiceAccountController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Portal;
using FatturaFacile.Api.SupplierPortals;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SupplierPortals;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>The second factor of the signed-in portal user and the users of its organisation. Anonymous for the application: the bearer supplier session is checked in every handler.</summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/supplier-self-service")]
[Produces("application/json")]
[AllowAnonymous]
public sealed class SupplierSelfServiceAccountController(ISender mediator) : ControllerBase
{
    /// <summary>Starts the setup of a second factor.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("auth/2fa/setup", Name = "supplier-self-service.auth.2fa.setup")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalAuthPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> TwoFactorSetup([FromBody] SupplierTwoFactorInput input, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new BeginSupplierTwoFactorCommand(PortalHttpRequest.BearerToken(Request), input?.Method), cancellationToken).ConfigureAwait(false)));

    /// <summary>Turns the second factor on.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("auth/2fa/enable", Name = "supplier-self-service.auth.2fa.enable")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalAuthPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> TwoFactorEnable([FromBody] SupplierTwoFactorInput input, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new EnableSupplierTwoFactorCommand(PortalHttpRequest.BearerToken(Request), input?.Method, input?.Code, SupplierPortalHttp.Client(HttpContext)), cancellationToken).ConfigureAwait(false)));

    /// <summary>Mails the code that turns the email second factor off.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("auth/2fa/send-code", Name = "supplier-self-service.auth.2fa.send-code")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalAuthPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> TwoFactorSendCode(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new SendSupplierTwoFactorCodeCommand(PortalHttpRequest.BearerToken(Request)), cancellationToken).ConfigureAwait(false)));

    /// <summary>Turns the second factor off.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("auth/2fa/disable", Name = "supplier-self-service.auth.2fa.disable")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalAuthPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> TwoFactorDisable([FromBody] SupplierTwoFactorInput input, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new DisableSupplierTwoFactorCommand(PortalHttpRequest.BearerToken(Request), input?.Code, SupplierPortalHttp.Client(HttpContext)), cancellationToken).ConfigureAwait(false)));

    /// <summary>The users of the supplier.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("org/users", Name = "supplier-self-service.org.users.index")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Users(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListOrgUsersQuery(PortalHttpRequest.BearerToken(Request)), cancellationToken).ConfigureAwait(false)));

    /// <summary>Invites a colleague.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("org/users", Name = "supplier-self-service.org.users.store")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Invite([FromBody] OrgUserInput input, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, ApiResponse.Success(await mediator.Send(new InviteOrgUserCommand(PortalHttpRequest.BearerToken(Request), input, SupplierPortalHttp.Client(HttpContext)), cancellationToken).ConfigureAwait(false)));

    /// <summary>Changes a colleague.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPut("org/users/{id:guid}", Name = "supplier-self-service.org.users.update")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] OrgUserChangesInput input, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new UpdateOrgUserCommand(PortalHttpRequest.BearerToken(Request), id, input, SupplierPortalHttp.Client(HttpContext)), cancellationToken).ConfigureAwait(false)));

    /// <summary>Suspends a colleague.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("org/users/{id:guid}/suspend", Name = "supplier-self-service.org.users.suspend")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Suspend(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ChangeOrgUserStatusCommand(PortalHttpRequest.BearerToken(Request), id, Suspend: true, SupplierPortalHttp.Client(HttpContext)), cancellationToken).ConfigureAwait(false)));

    /// <summary>Reactivates a colleague.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("org/users/{id:guid}/reactivate", Name = "supplier-self-service.org.users.reactivate")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reactivate(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ChangeOrgUserStatusCommand(PortalHttpRequest.BearerToken(Request), id, Suspend: false, SupplierPortalHttp.Client(HttpContext)), cancellationToken).ConfigureAwait(false)));
}
