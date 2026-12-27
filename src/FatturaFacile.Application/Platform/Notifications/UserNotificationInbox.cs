// <copyright file="UserNotificationInbox.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Realtime;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>The inbox of one user in the active company: adding entries, counting and pushing the live counter.</summary>
/// <param name="notifications">The entries.</param>
/// <param name="preferences">The preferences.</param>
/// <param name="publisher">The live channel.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UserNotificationInbox(
    IRepository<UserNotification> notifications,
    IRepository<UserNotificationPreference> preferences,
    IRealtimePublisher publisher,
    IUnitOfWork unitOfWork,
    IMapper mapper)
{
    /// <summary>Adds an entry unless the user switched the category off in the app, and tells the open clients.</summary>
    /// <param name="entry">The entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AddAsync(UserNotification entry, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entry);
        return AddCoreAsync(entry, cancellationToken);
    }

    /// <summary>Counts the unread entries.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The count.</returns>
    public Task<int> UnreadCountAsync(Guid userId, CancellationToken cancellationToken) =>
        notifications.CountAsync(n => n.UserId == userId && n.ArchivedAt == null && n.ReadAt == null, cancellationToken);

    /// <summary>Pushes the unread counter to the open clients of the user.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="latest">The entry that caused the change, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task PublishAsync(Guid userId, UserNotification? latest, CancellationToken cancellationToken)
    {
        var count = await UnreadCountAsync(userId, cancellationToken).ConfigureAwait(false);
        var payload = latest is null ? null : mapper.Map<NotificationPayload>(latest);
        await publisher.PublishNotificationsChangedAsync(userId, new NotificationsChangedEvent(count, payload), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Gets an entry of the user that is still in the inbox.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="id">The entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked entry.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">There is no such entry for the user.</exception>
    public async Task<UserNotification> RequireAsync(Guid userId, Guid id, CancellationToken cancellationToken)
    {
        var entry = await notifications.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return entry is { ArchivedAt: null } && entry.UserId == userId
            ? entry
            : throw Domain.Exceptions.EntityNotFoundException.For("Notification", id.ToString());
    }

    private async Task AddCoreAsync(UserNotification entry, CancellationToken cancellationToken)
    {
        var userId = entry.UserId;
        var category = entry.Category;
        if (await preferences.AnyAsync(p => p.UserId == userId && p.Category == category && p.Channel == NotificationCatalog.InAppChannel && !p.Enabled, cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        await notifications.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await PublishAsync(userId, entry, cancellationToken).ConfigureAwait(false);
    }
}
