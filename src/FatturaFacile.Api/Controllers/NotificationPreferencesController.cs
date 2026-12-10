// <copyright file="NotificationPreferencesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Reports.Preferences;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The scheduled ERP report preferences of the signed-in user (Laravel "NotificationPreferenceController"). Every
/// authenticated user of the company may use it.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/notification-preferences")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
public sealed class NotificationPreferencesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Gets the preferences of the user with the company defaults and the choices of the form.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The preferences, the company settings and the choices.</returns>
    [HttpGet("", Name = "notification-preferences.show")]
    [ProducesResponseType<ApiResponse<NotificationPreferencesViewDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var view = await mediator.Send(new GetNotificationPreferencesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("reports.messages.preferences_retrieved", "Scheduled report notification preferences retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(view, message));
    }

    /// <summary>Creates or replaces the preferences of the user. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The preferences.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored preferences.</returns>
    [HttpPut("", Name = "notification-preferences.update")]
    [ProducesResponseType<ApiResponse<NotificationPreferenceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update([FromBody] UpdateNotificationPreferencesCommand body, CancellationToken cancellationToken)
    {
        var preference = await mediator.Send(body, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("reports.messages.preferences_saved", "Scheduled report notification preferences saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(preference, message));
    }
}
