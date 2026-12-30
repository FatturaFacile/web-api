// <copyright file="KpiAlertDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>A threshold breach.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="RuleId">The rule.</param>
/// <param name="KpiCode">The indicator.</param>
/// <param name="Severity">"warning" or "critical".</param>
/// <param name="ObservedValue">The value observed.</param>
/// <param name="ThresholdValue">The boundary crossed.</param>
/// <param name="Status">"open" or "acknowledged".</param>
/// <param name="Channels">The channels.</param>
/// <param name="TriggeredAt">When it was seen (UTC).</param>
/// <param name="DeepLink">The link into the mobile apps.</param>
public sealed record KpiAlertDto(Guid Id, Guid RuleId, string KpiCode, string Severity, decimal ObservedValue, decimal ThresholdValue, string Status, IReadOnlyList<string> Channels, DateTime TriggeredAt, string DeepLink);
