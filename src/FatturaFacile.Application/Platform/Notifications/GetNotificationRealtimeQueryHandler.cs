// <copyright file="GetNotificationRealtimeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LocalizationAdmin;
using FatturaFacile.Application.Realtime;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="GetNotificationRealtimeQuery"/>.</summary>
/// <param name="user">The caller.</param>
public sealed class GetNotificationRealtimeQueryHandler(NotificationUser user) : IRequestHandler<GetNotificationRealtimeQuery, NotificationRealtimeDto>
{
    /// <inheritdoc/>
    public Task<NotificationRealtimeDto> Handle(GetNotificationRealtimeQuery request, CancellationToken cancellationToken) =>
        Task.FromResult(new NotificationRealtimeDto(Enabled: true, GetTranslationRealtimeQueryHandler.HubPath, RealtimeGroups.User(user.RequireId()), RealtimeEventNames.NotificationsChanged));
}
