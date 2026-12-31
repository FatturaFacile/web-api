// <copyright file="GetNotificationBrandingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Gets the branding, or the defaults.</summary>
public sealed record GetNotificationBrandingQuery : IRequest<NotificationBrandingDto>;
