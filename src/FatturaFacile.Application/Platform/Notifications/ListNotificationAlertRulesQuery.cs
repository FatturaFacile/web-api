// <copyright file="ListNotificationAlertRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Lists the alert rules.</summary>
public sealed record ListNotificationAlertRulesQuery : IRequest<NotificationAlertRuleListDto>;
