// <copyright file="GetNotificationRealtimeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Gets the live channel of the user.</summary>
public sealed record GetNotificationRealtimeQuery : IRequest<NotificationRealtimeDto>;
