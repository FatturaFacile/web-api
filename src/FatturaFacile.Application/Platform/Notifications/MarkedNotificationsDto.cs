// <copyright file="MarkedNotificationsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>The outcome of marking several entries.</summary>
/// <param name="Marked">The entries marked as read.</param>
public sealed record MarkedNotificationsDto(int Marked);
