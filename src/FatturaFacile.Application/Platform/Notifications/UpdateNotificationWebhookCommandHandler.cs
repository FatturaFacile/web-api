// <copyright file="UpdateNotificationWebhookCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Integrations.Webhooks;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>
/// Handles <see cref="UpdateNotificationWebhookCommand"/>. Whoever changes the address becomes the owner, so that nobody
/// can redirect the notifications of a colleague to a server of their choice.
/// </summary>
/// <param name="user">The caller.</param>
/// <param name="webhooks">The webhooks.</param>
/// <param name="transport">The transport.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateNotificationWebhookCommandHandler(
    NotificationUser user,
    IRepository<NotificationWebhook> webhooks,
    IWebhookTransport transport,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateNotificationWebhookCommand, NotificationWebhookDto>
{
    /// <inheritdoc/>
    public Task<NotificationWebhookDto> Handle(UpdateNotificationWebhookCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NotificationWebhookDto> HandleCoreAsync(UpdateNotificationWebhookCommand request, CancellationToken cancellationToken)
    {
        var userId = user.RequireId();
        var webhook = await webhooks.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For("Webhook", request.Id.ToString());
        if (request.Url is { } url && !string.Equals(url, webhook.Url, StringComparison.Ordinal))
        {
            await NotificationWebhookRules.EnsureSafeAsync(transport, url, cancellationToken).ConfigureAwait(false);
            webhook.Url = url;
            webhook.UserId = userId;
        }

        webhook.Name = request.Name ?? webhook.Name;
        webhook.EventKeysJson = request.EventKeys is null ? webhook.EventKeysJson : NotificationWebhookRules.Serialize(request.EventKeys);
        webhook.TimeoutSeconds = request.TimeoutSeconds ?? webhook.TimeoutSeconds;
        webhook.IsActive = request.IsActive ?? webhook.IsActive;
        webhooks.Update(webhook);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return NotificationWebhookRules.Present(webhook);
    }
}
