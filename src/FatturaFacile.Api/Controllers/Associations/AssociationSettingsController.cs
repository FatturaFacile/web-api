// <copyright file="AssociationSettingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Associations.Settings;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The settings of the associations module.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations/settings")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationSettingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    /// <summary>Shows the settings of the module.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    [HttpGet("", Name = "associations.settings.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<AssociationSettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAssociationSettingsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.settings_loaded", "Settings retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes the settings sent.</summary>
    /// <param name="payload">The settings, by name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    [HttpPut("", Name = "associations.settings.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AssociationSettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Update([FromBody] IDictionary<string, JsonElement> payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return UpdateCoreAsync(payload, cancellationToken);
    }

    private async Task<IActionResult> UpdateCoreAsync(IDictionary<string, JsonElement> payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UpdateAssociationSettingsCommand(payload.AsReadOnly()), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.settings_updated", "Settings saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
