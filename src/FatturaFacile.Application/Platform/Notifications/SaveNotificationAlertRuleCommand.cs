// <copyright file="SaveNotificationAlertRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Creates a rule, or changes the one of the route.</summary>
/// <param name="Name">The name.</param>
/// <param name="Metric">The figure.</param>
/// <param name="Threshold">The limit.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Category">The category.</param>
/// <param name="RecipientUserIds">The recipients.</param>
/// <param name="IsActive">Whether it is evaluated.</param>
public sealed record SaveNotificationAlertRuleCommand(string? Name, string? Metric, decimal? Threshold, string? Currency, string? Category, IReadOnlyList<Guid>? RecipientUserIds, bool? IsActive) : IRequest<NotificationAlertRuleDto>
{
    /// <summary>Gets the rule to change, taken from the route.</summary>
    public Guid? Id { get; init; }
}
