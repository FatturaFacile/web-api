// <copyright file="ListNotificationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Realtime;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="ListNotificationsQuery"/>.</summary>
/// <param name="user">The caller.</param>
/// <param name="inbox">The inbox.</param>
/// <param name="notifications">The entries.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListNotificationsQueryHandler(NotificationUser user, UserNotificationInbox inbox, IRepository<UserNotification> notifications, IQueryExecutor executor, IMapper mapper) : IRequestHandler<ListNotificationsQuery, NotificationPageDto>
{
    /// <inheritdoc/>
    public Task<NotificationPageDto> Handle(ListNotificationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NotificationPageDto> HandleCoreAsync(ListNotificationsQuery request, CancellationToken cancellationToken)
    {
        var userId = user.RequireId();
        var unreadOnly = request.Unread == true;
        var page = request.Page ?? 1;
        var perPage = request.PerPage ?? GridRequest.DefaultPerPage;
        var query = notifications.Query().Where(n => n.UserId == userId && n.ArchivedAt == null && (!unreadOnly || n.ReadAt == null));
        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var rows = await executor.ToListAsync(query.OrderByDescending(n => n.CreatedAt).ThenByDescending(n => n.Id).Skip((page - 1) * perPage).Take(perPage), cancellationToken).ConfigureAwait(false);
        var items = rows.Select(mapper.Map<NotificationPayload>).ToList();
        var unread = await inbox.UnreadCountAsync(userId, cancellationToken).ConfigureAwait(false);
        return new NotificationPageDto(new GridPagedResult<NotificationPayload>(items, total, page, perPage), unread);
    }
}
