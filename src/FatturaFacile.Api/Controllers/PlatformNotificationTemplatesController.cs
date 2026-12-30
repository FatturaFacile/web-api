// <copyright file="PlatformNotificationTemplatesController.cs" company="Fattura Facile">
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

/// <summary>The notification e-mails and their branding, for owners and administrators.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/platform/notifications")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
[ModuleAccess("platform")]
public sealed class PlatformNotificationTemplatesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the templates.</summary>
    /// <param name="eventKey">The event.</param>
    /// <param name="locale">The language.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("templates", Name = "api.v1.platform.notifications.templates.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<NotificationTemplateDto>>>(StatusCodes.Status200OK)]
    public Task<IActionResult> Templates([FromQuery(Name = "event_key")] string? eventKey, [FromQuery] string? locale, CancellationToken cancellationToken) =>
        AnswerAsync(new ListNotificationTemplatesQuery(eventKey, locale), "platform_notifications.templates", "Templates loaded.", cancellationToken);

    /// <summary>Changes a template; a default gets a company copy.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The changes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("templates/{id:guid}", Name = "api.v1.platform.notifications.templates.update")]
    [ModuleAccess("platform", ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<NotificationTemplateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Save(Guid id, [FromBody] SaveNotificationTemplateCommand body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return AnswerAsync(body with { Id = id }, "platform_notifications.template_saved", "Template saved.", cancellationToken);
    }

    /// <summary>Renders a template with sample values.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("templates/{id:guid}/preview", Name = "api.v1.platform.notifications.templates.preview")]
    [ModuleAccess("platform", ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<NotificationEmail>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> Preview(Guid id, [FromBody] PreviewNotificationTemplateCommand? body, CancellationToken cancellationToken) =>
        AnswerAsync((body ?? new PreviewNotificationTemplateCommand(Variables: null)) with { Id = id }, "platform_notifications.template_preview", "Preview created.", cancellationToken);

    /// <summary>Sends a test e-mail.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The recipient.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("templates/{id:guid}/test-send", Name = "api.v1.platform.notifications.templates.test-send")]
    [ModuleAccess("platform", ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<NotificationTestSendDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> TestSend(Guid id, [FromBody] TestNotificationTemplateCommand? body, CancellationToken cancellationToken) =>
        AnswerAsync((body ?? new TestNotificationTemplateCommand(Email: null)) with { Id = id }, "platform_notifications.test_sent", "Test e-mail processed.", cancellationToken);

    /// <summary>Gets the branding.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("branding", Name = "api.v1.platform.notifications.branding.show")]
    [ProducesResponseType<ApiResponse<NotificationBrandingDto>>(StatusCodes.Status200OK)]
    public Task<IActionResult> Branding(CancellationToken cancellationToken) =>
        AnswerAsync(new GetNotificationBrandingQuery(), "platform_notifications.branding", "Branding loaded.", cancellationToken);

    /// <summary>Sets the branding.</summary>
    /// <param name="body">The branding.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("branding", Name = "api.v1.platform.notifications.branding.update")]
    [ModuleAccess("platform", ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<NotificationBrandingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> SaveBranding([FromBody] SaveNotificationBrandingCommand body, CancellationToken cancellationToken) =>
        AnswerAsync(body, "platform_notifications.branding_saved", "Branding saved.", cancellationToken);

    private async Task<IActionResult> AnswerAsync<T>(IRequest<T> request, string key, string fallback, CancellationToken cancellationToken, int status = StatusCodes.Status200OK)
    {
        var data = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return StatusCode(status, ApiResponse.Success(data, message));
    }
}
