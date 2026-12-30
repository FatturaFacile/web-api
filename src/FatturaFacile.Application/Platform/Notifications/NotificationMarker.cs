// <copyright file="NotificationMarker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Marks unread entries of the signed-in user as read.</summary>
/// <param name="user">The caller.</param>
/// <param name="inbox">The inbox.</param>
/// <param name="notifications">The entries.</param>
/// <param name="clock">The clock.</param>
/// <param name="tracker">The delivery register.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class NotificationMarker(
    NotificationUser user,
    UserNotificationInbox inbox,
    IRepository<UserNotification> notifications,
    IDateTimeProvider clock,
    NotificationOpenTracker tracker,
    IUnitOfWork unitOfWork)
{
    /// <summary>Marks the unread entries.</summary>
    /// <param name="ids">The entries, or <see langword="null"/> for all.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number marked.</returns>
    public async Task<MarkedNotificationsDto> MarkReadAsync(IReadOnlyList<Guid>? ids, CancellationToken cancellationToken)
    {
        var userId = user.RequireId();
        var unread = await notifications.ListAsync(n => n.UserId == userId && n.ArchivedAt == null && n.ReadAt == null, cancellationToken).ConfigureAwait(false);
        var chosen = ids is null ? unread : [.. unread.Where(n => ids.Contains(n.Id))];
        foreach (var entry in chosen)
        {
            entry.ReadAt = clock.UtcNow;
            notifications.Update(entry);
        }

        await tracker.OpenAsync(userId, [.. chosen.Select(n => n.Id)], cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await inbox.PublishAsync(userId, latest: null, cancellationToken).ConfigureAwait(false);
        return new MarkedNotificationsDto(chosen.Count);
    }
}
