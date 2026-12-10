// <copyright file="SupportBootstrapController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SupportBootstrap;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The bootstrap of the support account (Laravel "BootstrapSupportUserController"): anonymous, guarded by a secret that travels only in a
/// header, so it never lands in access logs or browser history. Without a configured secret the route stays closed.
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/system/bootstrap-support")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.SupportBootstrapPolicy)]
public sealed class SupportBootstrapController(ISender mediator) : ControllerBase
{
    /// <summary>The header that carries the secret.</summary>
    public const string SecretHeader = "X-Bootstrap-Secret";

    /// <summary>
    /// Creates the support account when it does not exist and mails it the credentials; an account that exists is left alone.
    /// </summary>
    /// <param name="secret">The value of the "X-Bootstrap-Secret" header.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 when the account was created, 200 when it was already present.</returns>
    [HttpGet(Name = "system.bootstrap-support")]
    [ProducesResponseType<ApiResponse<SupportBootstrapData>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<SupportBootstrapData>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Bootstrap([FromHeader(Name = SecretHeader)] string? secret, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new BootstrapSupportUserCommand(secret), cancellationToken).ConfigureAwait(false);
        var data = new SupportBootstrapData(result.Created, result.Email, result.EmailDispatched, result.User);
        return StatusCode(
            result.Created ? StatusCodes.Status201Created : StatusCodes.Status200OK,
            ApiResponse.Success(data, result.Message));
    }
}
