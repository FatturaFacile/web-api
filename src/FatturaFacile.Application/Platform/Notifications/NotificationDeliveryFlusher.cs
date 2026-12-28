// <copyright file="NotificationDeliveryFlusher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Sends the held messages of the active company that are due; several digest entries leave as one message.</summary>
/// <param name="deliveries">The register.</param>
/// <param name="store">The settings of the users.</param>
/// <param name="sender">The sender.</param>
/// <param name="translator">The translator.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class NotificationDeliveryFlusher(
    IRepository<NotificationDelivery> deliveries,
    NotificationSettingStore store,
    NotificationChannelSender sender,
    ITranslator translator,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Sends what is due.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of messages handed over.</returns>
    public async Task<int> FlushAsync(CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var due = await deliveries.ListAsync(d => d.Status == NotificationDeliveryStatuses.Queued && d.DueAt <= now, cancellationToken).ConfigureAwait(false);
        var sent = 0;
        foreach (var user in due.GroupBy(d => d.UserId))
        {
            var setting = await store.GetAsync(user.Key, create: false, cancellationToken).ConfigureAwait(false);
            if (NotificationSchedule.SilencedUntil(setting, now) is { } until)
            {
                foreach (var delivery in user)
                {
                    delivery.DueAt = until;
                    deliveries.Update(delivery);
                }

                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                continue;
            }

            foreach (var group in user.GroupBy(d => (d.Channel, d.Digest)))
            {
                var rows = group.OrderBy(d => d.CreatedAt).ToList();
                if (group.Key.Digest && rows.Count > 1)
                {
                    var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["count"] = rows.Count };
                    var title = await translator.TranslateAsync("platform_notifications.digest_title", locale: null, parameters, cancellationToken).ConfigureAwait(false)
                        ?? string.Create(CultureInfo.InvariantCulture, $"Notification digest ({rows.Count})");
                    await sender.SendAsync(rows, title, string.Join('\n', rows.Select(d => "- " + d.Title)), cancellationToken).ConfigureAwait(false);
                    sent++;
                    continue;
                }

                foreach (var delivery in rows)
                {
                    await sender.SendAsync([delivery], delivery.Title, delivery.Body, cancellationToken).ConfigureAwait(false);
                    sent++;
                }
            }
        }

        return sent;
    }
}
