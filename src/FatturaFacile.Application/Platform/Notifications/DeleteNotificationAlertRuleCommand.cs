// <copyright file="DeleteNotificationAlertRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Deletes an alert rule.</summary>
/// <param name="Id">The rule.</param>
public sealed record DeleteNotificationAlertRuleCommand(Guid Id) : IRequest<Unit>;
