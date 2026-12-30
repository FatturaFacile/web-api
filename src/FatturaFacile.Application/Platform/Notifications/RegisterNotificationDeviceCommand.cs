// <copyright file="RegisterNotificationDeviceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Registers or refreshes a push token; a token known for someone else moves to the caller.</summary>
/// <param name="Platform">"ios", "android" or "web".</param>
/// <param name="Token">The push token.</param>
/// <param name="Name">The name.</param>
public sealed record RegisterNotificationDeviceCommand(string? Platform, string? Token, string? Name) : IRequest<NotificationDeviceDto>;
