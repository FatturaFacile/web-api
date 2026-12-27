// <copyright file="GetNotificationMatrixQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Gets the preference matrix.</summary>
public sealed record GetNotificationMatrixQuery : IRequest<NotificationPreferenceMatrixDto>;
