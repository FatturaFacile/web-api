// <copyright file="SsoProviderSettingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Security;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Iam.Sso;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The OpenID Connect provider of the current tenant ("settings/security/sso"), module "system".
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/settings/security/sso")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SsoProviderSettingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module that guards the endpoints.
    /// </summary>
    public const string Module = "system";

    /// <summary>
    /// Shows the provider (null data when none is configured).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The provider.</returns>
    [HttpGet(Name = "settings.security.sso")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SsoProviderDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var provider = await mediator.Send(new GetSsoProviderQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(provider, await Text("iam.sso.retrieved", "Single sign-on settings retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Creates or updates the provider.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The provider.</returns>
    [HttpPut(Name = "settings.security.sso.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SsoProviderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Upsert([FromBody] JsonElement body, [FromServices] IValidator<UpsertSsoProviderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = SsoProviderPayload.Read(body, reader);
        var provider = await mediator.Send(await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(provider, await Text("iam.sso.updated", "Single sign-on settings updated successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Removes the provider.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The confirmation.</returns>
    [HttpDelete(Name = "settings.security.sso.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteSsoProviderCommand(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, await Text("iam.sso.removed", "Single sign-on removed successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Reads the discovery document of the issuer again.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The provider.</returns>
    [HttpPost("discovery", Name = "settings.security.sso.discovery")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
    [ProducesResponseType<ApiResponse<SsoProviderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> RefreshDiscovery(CancellationToken cancellationToken)
    {
        var provider = await mediator.Send(new RefreshSsoDiscoveryCommand(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(provider, await Text("iam.sso.discovered", "Provider endpoints refreshed successfully.", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> Text(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(key, fallback, cancellationToken);
}
