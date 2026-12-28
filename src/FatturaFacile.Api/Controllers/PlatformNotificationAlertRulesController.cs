// <copyright file="PlatformNotificationAlertRulesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Platform.Notifications;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The alert rules of the company, for owners and administrators.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/platform/notification-alert-rules")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
[ModuleAccess("platform")]
public sealed class PlatformNotificationAlertRulesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the rules and the figures.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("", Name = "api.v1.platform.notification-alert-rules.index")]
    [ProducesResponseType<ApiResponse<NotificationAlertRuleListDto>>(StatusCodes.Status200OK)]
    public Task<IActionResult> Index(CancellationToken cancellationToken) =>
        AnswerAsync(new ListNotificationAlertRulesQuery(), "platform_notifications.alert_rules", "Alert rules loaded.", cancellationToken);

    /// <summary>Creates a rule.</summary>
    /// <param name="body">The rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("", Name = "api.v1.platform.notification-alert-rules.store")]
    [ModuleAccess("platform", ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<NotificationAlertRuleDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Store([FromBody] SaveNotificationAlertRuleCommand body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return AnswerAsync(body with { Id = null }, "platform_notifications.alert_rule_saved", "Alert rule saved.", cancellationToken, StatusCodes.Status201Created);
    }

    /// <summary>Changes a rule.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("{id:guid}", Name = "api.v1.platform.notification-alert-rules.update")]
    [ModuleAccess("platform", ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<NotificationAlertRuleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Change(Guid id, [FromBody] SaveNotificationAlertRuleCommand body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return AnswerAsync(body with { Id = id }, "platform_notifications.alert_rule_saved", "Alert rule saved.", cancellationToken);
    }

    /// <summary>Deletes a rule.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpDelete("{id:guid}", Name = "api.v1.platform.notification-alert-rules.destroy")]
    [ModuleAccess("platform", ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteNotificationAlertRuleCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    private async Task<IActionResult> AnswerAsync<T>(IRequest<T> request, string key, string fallback, CancellationToken cancellationToken, int status = StatusCodes.Status200OK)
    {
        var data = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return StatusCode(status, ApiResponse.Success(data, message));
    }
}
