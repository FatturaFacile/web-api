// <copyright file="RetryNotificationDeliveryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Sends a failed delivery of the signed-in user again.</summary>
/// <param name="Id">The delivery.</param>
public sealed record RetryNotificationDeliveryCommand(Guid Id) : IRequest<NotificationDeliveryDto>;
