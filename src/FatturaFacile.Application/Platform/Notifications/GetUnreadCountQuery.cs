// <copyright file="GetUnreadCountQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Counts the unread entries.</summary>
public sealed record GetUnreadCountQuery : IRequest<UnreadCountDto>;
