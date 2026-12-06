// <copyright file="SamlProviderSettingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Security;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Iam.Saml;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The SAML provider of the current tenant ("settings/security/saml"), module "system".
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/settings/security/saml")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SamlProviderSettingsController(ISender mediator, ResourceMessages messages) : ControllerBase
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
    [HttpGet(Name = "settings.security.saml")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SamlProviderDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var provider = await mediator.Send(new GetSamlProviderQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(provider, await Text("iam.saml.retrieved", "SAML settings retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Creates or updates the provider.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The provider.</returns>
    [HttpPut(Name = "settings.security.saml.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SamlProviderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Upsert([FromBody] JsonElement body, [FromServices] IValidator<UpsertSamlProviderCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = SamlProviderPayload.Read(body, reader);
        var provider = await mediator.Send(await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(provider, await Text("iam.saml.updated", "SAML settings updated successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Removes the provider.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The confirmation.</returns>
    [HttpDelete(Name = "settings.security.saml.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteSamlProviderCommand(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, await Text("iam.saml.removed", "SAML provider removed successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Downloads the identity provider metadata again.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The provider.</returns>
    [HttpPost("metadata", Name = "settings.security.saml.metadata")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
    [ProducesResponseType<ApiResponse<SamlProviderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> RefreshMetadata(CancellationToken cancellationToken)
    {
        var provider = await mediator.Send(new RefreshSamlMetadataCommand(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(provider, await Text("iam.saml.metadata_refreshed", "Identity provider metadata refreshed successfully.", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> Text(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(key, fallback, cancellationToken);
}
