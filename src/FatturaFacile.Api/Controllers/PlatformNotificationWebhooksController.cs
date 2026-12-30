// <copyright file="PlatformNotificationWebhooksController.cs" company="Fattura Facile">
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

/// <summary>The outbound notification webhooks of the company, for owners and administrators.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/platform/notifications/webhooks")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
[ModuleAccess("platform")]
public sealed class PlatformNotificationWebhooksController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the webhooks.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("", Name = "api.v1.platform.notifications.webhooks.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<NotificationWebhookDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new ListNotificationWebhooksQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("platform_notifications.webhooks", "Webhooks loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }

    /// <summary>Registers a webhook; the signing secret is returned only here.</summary>
    /// <param name="body">The webhook.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("", Name = "api.v1.platform.notifications.webhooks.store")]
    [ModuleAccess("platform", ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<NotificationWebhookDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Store([FromBody] CreateNotificationWebhookCommand body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return SavedAsync(body, StatusCodes.Status201Created, cancellationToken);
    }

    /// <summary>Changes a webhook.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The values to change.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("{id:guid}", Name = "api.v1.platform.notifications.webhooks.update")]
    [ModuleAccess("platform", ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<NotificationWebhookDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Change(Guid id, [FromBody] UpdateNotificationWebhookCommand body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return SavedAsync(body with { Id = id }, StatusCodes.Status200OK, cancellationToken);
    }

    /// <summary>Deletes a webhook.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpDelete("{id:guid}", Name = "api.v1.platform.notifications.webhooks.destroy")]
    [ModuleAccess("platform", ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteNotificationWebhookCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Posts a test event; 502 when the server does not accept it.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/test", Name = "api.v1.platform.notifications.webhooks.test")]
    [ModuleAccess("platform", ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<NotificationWebhookResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<NotificationWebhookResultDto>>(StatusCodes.Status502BadGateway)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Test(Guid id, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(new TestNotificationWebhookCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("platform_notifications.webhook_tested", "Test event processed.", cancellationToken).ConfigureAwait(false);
        return StatusCode(data.Ok ? StatusCodes.Status200OK : StatusCodes.Status502BadGateway, ApiResponse.Success(data, message));
    }

    private async Task<IActionResult> SavedAsync(IRequest<NotificationWebhookDto> request, int status, CancellationToken cancellationToken)
    {
        var data = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("platform_notifications.webhook_saved", "Webhook saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(status, ApiResponse.Success(data, message));
    }
}
