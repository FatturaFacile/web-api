// <copyright file="NotificationRealtimeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>How to receive the live unread counter (SignalR).</summary>
/// <param name="Enabled">Whether live changes are pushed.</param>
/// <param name="HubUrl">The hub path.</param>
/// <param name="Channel">The group of the user.</param>
/// <param name="Event">The event name.</param>
public sealed record NotificationRealtimeDto(bool Enabled, string HubUrl, string Channel, string Event);
