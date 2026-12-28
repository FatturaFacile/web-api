// <copyright file="ListNotificationWebhooksQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Lists the webhooks of the company, newest first.</summary>
public sealed record ListNotificationWebhooksQuery : IRequest<IReadOnlyList<NotificationWebhookDto>>;
