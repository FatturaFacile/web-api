// <copyright file="UnreadCountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>The unread counter.</summary>
/// <param name="UnreadCount">The unread entries.</param>
public sealed record UnreadCountDto(int UnreadCount);
