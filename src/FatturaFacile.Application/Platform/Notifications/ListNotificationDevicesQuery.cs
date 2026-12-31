// <copyright file="ListNotificationDevicesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Lists the devices of the signed-in user.</summary>
public sealed record ListNotificationDevicesQuery : IRequest<IReadOnlyList<NotificationDeviceDto>>;
