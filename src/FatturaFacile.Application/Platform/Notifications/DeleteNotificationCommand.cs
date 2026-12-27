// <copyright file="DeleteNotificationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Removes one entry.</summary>
/// <param name="Id">The entry.</param>
public sealed record DeleteNotificationCommand(Guid Id) : IRequest<Unit>;
