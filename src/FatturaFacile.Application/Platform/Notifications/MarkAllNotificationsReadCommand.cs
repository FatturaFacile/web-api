// <copyright file="MarkAllNotificationsReadCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Marks every unread entry as read.</summary>
public sealed record MarkAllNotificationsReadCommand : IRequest<MarkedNotificationsDto>;
