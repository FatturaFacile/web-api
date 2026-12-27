// <copyright file="MarkNotificationsReadCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Marks the chosen entries as read; unknown entries are ignored.</summary>
/// <param name="Ids">The entries.</param>
public sealed record MarkNotificationsReadCommand(IReadOnlyList<Guid>? Ids) : IRequest<MarkedNotificationsDto>;
