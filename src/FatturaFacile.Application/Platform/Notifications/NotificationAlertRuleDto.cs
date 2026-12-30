// <copyright file="NotificationAlertRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>An alert rule.</summary>
/// <param name="Id">The rule.</param>
/// <param name="Name">The name.</param>
/// <param name="Metric">The figure.</param>
/// <param name="Threshold">The limit.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Category">The category.</param>
/// <param name="RecipientUserIds">The recipients; empty for owners and administrators.</param>
/// <param name="IsActive">Whether it is evaluated.</param>
public sealed record NotificationAlertRuleDto(Guid Id, string Name, string Metric, decimal Threshold, string? Currency, string Category, IReadOnlyList<Guid> RecipientUserIds, bool IsActive);
