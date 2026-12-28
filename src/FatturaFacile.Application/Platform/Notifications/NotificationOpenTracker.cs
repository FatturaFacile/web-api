// <copyright file="NotificationOpenTracker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Marks the sent deliveries of read inbox entries as opened.</summary>
/// <param name="deliveries">The register.</param>
/// <param name="clock">The clock.</param>
public sealed class NotificationOpenTracker(IRepository<NotificationDelivery> deliveries, IDateTimeProvider clock)
{
    /// <summary>Adds the change to the unit of work.</summary>
    /// <param name="userId">The reader.</param>
    /// <param name="notificationIds">The entries read.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task OpenAsync(Guid userId, IReadOnlyList<Guid> notificationIds, CancellationToken cancellationToken)
    {
        var sent = await deliveries.ListAsync(d => d.UserId == userId && d.Status == NotificationDeliveryStatuses.Sent && d.NotificationId != null, cancellationToken).ConfigureAwait(false);
        foreach (var delivery in sent.Where(d => notificationIds.Contains(d.NotificationId!.Value)))
        {
            delivery.Status = NotificationDeliveryStatuses.Opened;
            delivery.OpenedAt = clock.UtcNow;
            deliveries.Update(delivery);
        }
    }
}
