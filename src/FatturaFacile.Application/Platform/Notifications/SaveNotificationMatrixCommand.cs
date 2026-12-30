// <copyright file="SaveNotificationMatrixCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Switches categories per channel; only the listed combinations change.</summary>
/// <param name="Preferences">The changes.</param>
public sealed record SaveNotificationMatrixCommand(IReadOnlyList<NotificationPreferenceChange>? Preferences) : IRequest<NotificationPreferenceMatrixDto>;
