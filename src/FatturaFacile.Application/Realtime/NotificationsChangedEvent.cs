// <copyright file="NotificationsChangedEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Realtime;

/// <summary>
/// Payload of <see cref="RealtimeEventNames.NotificationsChanged"/>.
/// </summary>
/// <param name="UnreadCount">The unread counter after the change.</param>
/// <param name="Notification">The notification that triggered the change, if any.</param>
public sealed record NotificationsChangedEvent(int UnreadCount, NotificationPayload? Notification);
