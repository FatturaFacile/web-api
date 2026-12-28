// <copyright file="PlatformNotificationChannelsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Platform.Notifications;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The push devices and the delivery register of the signed-in user.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/platform/notifications")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
public sealed class PlatformNotificationChannelsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the devices.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("devices", Name = "api.v1.platform.notifications.devices.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<NotificationDeviceDto>>>(StatusCodes.Status200OK)]
    public Task<IActionResult> Devices(CancellationToken cancellationToken) =>
        AnswerAsync(new ListNotificationDevicesQuery(), "platform_notifications.devices", "Devices loaded.", cancellationToken);

    /// <summary>Registers or refreshes a push token.</summary>
    /// <param name="body">The device.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("devices", Name = "api.v1.platform.notifications.devices.store")]
    [ProducesResponseType<ApiResponse<NotificationDeviceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Register([FromBody] RegisterNotificationDeviceCommand body, CancellationToken cancellationToken) =>
        AnswerAsync(body, "platform_notifications.device_registered", "Device registered.", cancellationToken, StatusCodes.Status201Created);

    /// <summary>Removes a device.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpDelete("devices/{id:guid}", Name = "api.v1.platform.notifications.devices.destroy")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remove(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new RemoveNotificationDeviceCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Lists the delivery register, newest first.</summary>
    /// <param name="status">The state.</param>
    /// <param name="channel">The channel.</param>
    /// <param name="category">The category.</param>
    /// <param name="eventKey">The event.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entries with the paging metadata.</returns>
    [HttpGet("deliveries", Name = "api.v1.platform.notifications.deliveries.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<NotificationDeliveryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Deliveries(
        [FromQuery] string? status,
        [FromQuery] string? channel,
        [FromQuery] string? category,
        [FromQuery(Name = "event_key")] string? eventKey,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListNotificationDeliveriesQuery(status, channel, category, eventKey, page, perPage), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("platform_notifications.deliveries", "Deliveries loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result.Items, message, result.ToMeta()));
    }

    /// <summary>Sends a failed delivery again.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("deliveries/{id:guid}/retry", Name = "api.v1.platform.notifications.deliveries.retry")]
    [ProducesResponseType<ApiResponse<NotificationDeliveryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Retry(Guid id, CancellationToken cancellationToken) =>
        AnswerAsync(new RetryNotificationDeliveryCommand(id), "platform_notifications.retried", "Delivery sent again.", cancellationToken);

    private async Task<IActionResult> AnswerAsync<T>(IRequest<T> request, string key, string fallback, CancellationToken cancellationToken, int status = StatusCodes.Status200OK)
    {
        var data = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return StatusCode(status, ApiResponse.Success(data, message));
    }
}
