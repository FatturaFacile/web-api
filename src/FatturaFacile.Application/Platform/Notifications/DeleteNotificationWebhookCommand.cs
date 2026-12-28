// <copyright file="DeleteNotificationWebhookCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Deletes a webhook.</summary>
/// <param name="Id">The webhook.</param>
public sealed record DeleteNotificationWebhookCommand(Guid Id) : IRequest<bool>;
