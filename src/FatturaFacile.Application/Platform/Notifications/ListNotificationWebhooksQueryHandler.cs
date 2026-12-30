// <copyright file="ListNotificationWebhooksQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="ListNotificationWebhooksQuery"/>.</summary>
/// <param name="webhooks">The webhooks.</param>
public sealed class ListNotificationWebhooksQueryHandler(IRepository<NotificationWebhook> webhooks) : IRequestHandler<ListNotificationWebhooksQuery, IReadOnlyList<NotificationWebhookDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<NotificationWebhookDto>> Handle(ListNotificationWebhooksQuery request, CancellationToken cancellationToken)
    {
        var rows = await webhooks.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(w => w.CreatedAt).ThenByDescending(w => w.Id).Select(NotificationWebhookRules.Present)];
    }
}
