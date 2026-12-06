// <copyright file="PreferencesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Settings.Preferences;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Tenant preferences by group (Laravel "TenantPreferencesController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/settings/preferences")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
public sealed class PreferencesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module guarding the update.
    /// </summary>
    public const string Module = "system";

    /// <summary>
    /// Gets the preferences of every group; any member can read them.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The preferences by group.</returns>
    [HttpGet(Name = "settings.preferences")]
    [ProducesResponseType<ApiResponse<IReadOnlyDictionary<string, JsonElement>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var preferences = await mediator.Send(new GetPreferencesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("settings.messages.preferences_retrieved", "Preferences retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(preferences, message));
    }

    /// <summary>
    /// Updates one preference group; a null option is cleared and unknown options are dropped.
    /// </summary>
    /// <param name="group">The preference group.</param>
    /// <param name="body">The options to change.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored options of the group.</returns>
    [HttpPut("{group}", Name = "settings.preferences.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<JsonElement>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(string group, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var stored = await mediator.Send(new UpdatePreferencesCommand(group, body), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("settings.messages.preferences_updated", "Preferences updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(stored, message));
    }
}
