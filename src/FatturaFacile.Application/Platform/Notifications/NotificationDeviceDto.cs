// <copyright file="NotificationDeviceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>A registered device; the token is never returned.</summary>
/// <param name="Id">The device.</param>
/// <param name="Platform">The platform.</param>
/// <param name="Name">The name.</param>
/// <param name="LastSeenAt">When it was last registered.</param>
public sealed record NotificationDeviceDto(Guid Id, string Platform, string? Name, DateTime LastSeenAt);
