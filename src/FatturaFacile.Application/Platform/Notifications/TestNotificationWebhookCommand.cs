// <copyright file="TestNotificationWebhookCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Posts a test event to a webhook.</summary>
/// <param name="Id">The webhook.</param>
public sealed record TestNotificationWebhookCommand(Guid Id) : IRequest<NotificationWebhookResultDto>;
