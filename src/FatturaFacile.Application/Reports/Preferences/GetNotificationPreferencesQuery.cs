// <copyright file="GetNotificationPreferencesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Reports.Preferences;

/// <summary>
/// Gets the scheduled ERP report preferences of the signed-in user with the company defaults.
/// </summary>
public sealed record GetNotificationPreferencesQuery : IQuery<NotificationPreferencesViewDto>;
