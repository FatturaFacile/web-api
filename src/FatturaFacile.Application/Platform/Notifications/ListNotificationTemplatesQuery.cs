// <copyright file="ListNotificationTemplatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Lists the defaults and the copies of the company.</summary>
/// <param name="EventKey">The event.</param>
/// <param name="Locale">The language.</param>
public sealed record ListNotificationTemplatesQuery(string? EventKey, string? Locale) : IRequest<IReadOnlyList<NotificationTemplateDto>>;
