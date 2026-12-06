// <copyright file="PrivacySettingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Privacy.Compliance.AccessLogs;
using FatturaFacile.Application.Privacy.Compliance.DataMap;
using FatturaFacile.Application.Privacy.Compliance.Deadlines;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The privacy settings, the map of the personal data and the sensitive access log (Laravel "PrivacyOperationsController" and
/// "PrivacyComplianceController", module "system").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/settings/privacy")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PrivacySettingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module guarding the privacy endpoints (owners and administrators).
    /// </summary>
    public const string Module = "system";

    /// <summary>
    /// Gets the privacy settings.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    [HttpGet("settings", Name = "settings.privacy.settings.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PrivacySettingsDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ShowSettings(CancellationToken cancellationToken)
    {
        var settings = await mediator.Send(new GetPrivacySettingsQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(settings, await messages.TranslateAsync("privacy.messages.retrieved", "Data retrieved successfully", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Sets the answer period of the data subject requests. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The period.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    [HttpPut("settings", Name = "settings.privacy.settings.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PrivacySettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateSettings([FromBody] JsonElement body, [FromServices] IValidator<UpdatePrivacySettingsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdatePrivacySettingsCommand(reader.ReadInt(body, "dsr_deadline_days").Value);
        var settings = await mediator.Send(await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(settings, await messages.TranslateAsync("privacy.messages.settings_updated", "Privacy settings updated", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Builds the map of the personal data of the company.
    /// </summary>
    /// <param name="scan">"1" or "true" to look for unregistered tables.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The data map.</returns>
    [HttpGet("data-map", Name = "settings.privacy.data-map")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PrivacyDataMapDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> ShowDataMap([FromQuery] string? scan, CancellationToken cancellationToken)
    {
        var scanRequested = QueryFlags.Parse(scan) == true;
        var map = await mediator.Send(new GetPrivacyDataMapQuery(scanRequested), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(map, await messages.TranslateAsync("privacy.messages.retrieved", "Data retrieved successfully", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Lists the latest 200 lines of the sensitive data access log, newest first.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The log lines.</returns>
    [HttpGet("sensitive-access-logs", Name = "settings.privacy.sensitive-access-logs.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PrivacySensitiveAccessLogDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> SensitiveAccessLogs(CancellationToken cancellationToken)
    {
        var logs = await mediator.Send(new ListPrivacySensitiveAccessLogsQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(logs, await messages.TranslateAsync("privacy.messages.retrieved", "Data retrieved successfully", cancellationToken).ConfigureAwait(false)));
    }
}
