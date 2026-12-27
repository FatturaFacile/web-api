// <copyright file="MarkNotificationReadCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Realtime;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Marks one entry as read.</summary>
/// <param name="Id">The entry.</param>
public sealed record MarkNotificationReadCommand(Guid Id) : IRequest<NotificationPayload>;
