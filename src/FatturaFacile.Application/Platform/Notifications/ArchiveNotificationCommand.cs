// <copyright file="ArchiveNotificationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Realtime;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Archives one entry; it is marked read and leaves the inbox.</summary>
/// <param name="Id">The entry.</param>
public sealed record ArchiveNotificationCommand(Guid Id) : IRequest<NotificationPayload>;
