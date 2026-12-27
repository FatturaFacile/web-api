// <copyright file="GetNotificationSettingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Gets the do-not-disturb settings.</summary>
public sealed record GetNotificationSettingsQuery : IRequest<NotificationSettingsDto>;
