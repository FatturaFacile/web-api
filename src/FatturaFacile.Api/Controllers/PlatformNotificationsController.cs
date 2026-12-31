// <copyright file="PlatformNotificationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Platform.Notifications;
using FatturaFacile.Application.Realtime;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The notification centre of the signed-in user. Every member uses it for their own notifications only.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/platform/notifications")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
public sealed class PlatformNotificationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the inbox of the signed-in user, newest first.</summary>
    /// <param name="unread">"1" or "true" for unread entries only.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page, with "unread_count" in the metadata.</returns>
    [HttpGet("", Name = "api.v1.platform.notifications.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<NotificationPayload>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery] string? unread, [FromQuery] int? page, [FromQuery(Name = "per_page")] int? perPage, CancellationToken cancellationToken)
    {
        var unreadOnly = string.Equals(unread, "1", StringComparison.Ordinal) || string.Equals(unread, "true", StringComparison.OrdinalIgnoreCase);
        var result = await mediator.Send(new ListNotificationsQuery(unreadOnly, page, perPage), cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(result.Page.ToMeta(), StringComparer.Ordinal) { ["unread_count"] = result.UnreadCount };
        var message = await messages.TranslateAsync("platform_notifications.listed", "Notifications loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result.Page.Items, message, meta));
    }

    /// <summary>Counts the unread entries.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("unread-count", Name = "api.v1.platform.notifications.unread-count")]
    [ProducesResponseType<ApiResponse<UnreadCountDto>>(StatusCodes.Status200OK)]
    public Task<IActionResult> UnreadCount(CancellationToken cancellationToken) =>
        AnswerAsync(new GetUnreadCountQuery(), "platform_notifications.unread_count", "Unread notifications counted.", cancellationToken);

    /// <summary>Marks one entry as read.</summary>
    /// <param name="id">The notification.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/read", Name = "api.v1.platform.notifications.read")]
    [ProducesResponseType<ApiResponse<NotificationPayload>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> Read(Guid id, CancellationToken cancellationToken) =>
        AnswerAsync(new MarkNotificationReadCommand(id), "platform_notifications.read", "Notification marked as read.", cancellationToken);

    /// <summary>Marks every unread entry as read.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("read-all", Name = "api.v1.platform.notifications.read-all")]
    [ProducesResponseType<ApiResponse<MarkedNotificationsDto>>(StatusCodes.Status200OK)]
    public Task<IActionResult> ReadAll(CancellationToken cancellationToken) =>
        AnswerAsync(new MarkAllNotificationsReadCommand(), "platform_notifications.read_all", "Notifications marked as read.", cancellationToken);

    /// <summary>Marks the chosen entries as read.</summary>
    /// <param name="body">The entries.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("read-bulk", Name = "api.v1.platform.notifications.read-bulk")]
    [ProducesResponseType<ApiResponse<MarkedNotificationsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> ReadBulk([FromBody] MarkNotificationsReadCommand body, CancellationToken cancellationToken) =>
        AnswerAsync(body, "platform_notifications.read_all", "Notifications marked as read.", cancellationToken);

    /// <summary>Archives one entry.</summary>
    /// <param name="id">The notification.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/archive", Name = "api.v1.platform.notifications.archive")]
    [ProducesResponseType<ApiResponse<NotificationPayload>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> Archive(Guid id, CancellationToken cancellationToken) =>
        AnswerAsync(new ArchiveNotificationCommand(id), "platform_notifications.archived", "Notification archived.", cancellationToken);

    /// <summary>Removes one entry.</summary>
    /// <param name="id">The notification.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204.</returns>
    [HttpDelete("{id:guid}", Name = "api.v1.platform.notifications.destroy")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteNotificationCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Gets the preference matrix.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("preferences", Name = "api.v1.platform.notifications.preferences.show")]
    [ProducesResponseType<ApiResponse<NotificationPreferenceMatrixDto>>(StatusCodes.Status200OK)]
    public Task<IActionResult> Preferences(CancellationToken cancellationToken) =>
        AnswerAsync(new GetNotificationMatrixQuery(), "platform_notifications.preferences", "Notification preferences loaded.", cancellationToken);

    /// <summary>Switches categories per channel.</summary>
    /// <param name="body">The changes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("preferences", Name = "api.v1.platform.notifications.preferences.update")]
    [ProducesResponseType<ApiResponse<NotificationPreferenceMatrixDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> UpdatePreferences([FromBody] SaveNotificationMatrixCommand body, CancellationToken cancellationToken) =>
        AnswerAsync(body, "platform_notifications.preferences_saved", "Notification preferences saved.", cancellationToken);

    /// <summary>Gets the do-not-disturb settings.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("settings", Name = "api.v1.platform.notifications.settings.show")]
    [ProducesResponseType<ApiResponse<NotificationSettingsDto>>(StatusCodes.Status200OK)]
    public Task<IActionResult> Settings(CancellationToken cancellationToken) =>
        AnswerAsync(new GetNotificationSettingsQuery(), "platform_notifications.settings", "Notification settings loaded.", cancellationToken);

    /// <summary>Changes quiet hours, snooze and WhatsApp number.</summary>
    /// <param name="body">The changes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("settings", Name = "api.v1.platform.notifications.settings.update")]
    [ProducesResponseType<ApiResponse<NotificationSettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> UpdateSettings([FromBody] SaveNotificationSettingsCommand body, CancellationToken cancellationToken) =>
        AnswerAsync(body, "platform_notifications.settings_saved", "Notification settings saved.", cancellationToken);

    /// <summary>Gets how to receive the live unread counter.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("realtime", Name = "api.v1.platform.notifications.realtime")]
    [ProducesResponseType<ApiResponse<NotificationRealtimeDto>>(StatusCodes.Status200OK)]
    public Task<IActionResult> Realtime(CancellationToken cancellationToken) =>
        AnswerAsync(new GetNotificationRealtimeQuery(), "platform_notifications.realtime", "Live channel loaded.", cancellationToken);

    /// <summary>Starts linking the Telegram chat.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("channels/telegram/link", Name = "api.v1.platform.notifications.telegram.link")]
    [ProducesResponseType<ApiResponse<TelegramLinkDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public Task<IActionResult> LinkTelegram(CancellationToken cancellationToken) =>
        AnswerAsync(new LinkTelegramCommand(), "platform_notifications.telegram_link", "Open the link in Telegram and press Start.", cancellationToken);

    /// <summary>Disconnects the Telegram chat.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204.</returns>
    [HttpDelete("channels/telegram", Name = "api.v1.platform.notifications.telegram.unlink")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> UnlinkTelegram(CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new UnlinkTelegramCommand(), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    private async Task<IActionResult> AnswerAsync<T>(IRequest<T> request, string key, string fallback, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }
}
