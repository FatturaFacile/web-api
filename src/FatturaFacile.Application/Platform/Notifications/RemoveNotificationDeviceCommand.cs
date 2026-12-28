// <copyright file="RemoveNotificationDeviceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Removes a device of the signed-in user.</summary>
/// <param name="Id">The device.</param>
public sealed record RemoveNotificationDeviceCommand(Guid Id) : IRequest<Unit>;
