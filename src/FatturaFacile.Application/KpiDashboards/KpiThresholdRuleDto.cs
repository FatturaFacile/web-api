// <copyright file="KpiThresholdRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>A threshold rule.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="KpiCode">The indicator.</param>
/// <param name="Operator">The operator.</param>
/// <param name="WarningValue">The warning boundary.</param>
/// <param name="CriticalValue">The critical boundary.</param>
/// <param name="Channels">The channels.</param>
/// <param name="CooldownMinutes">The cooldown.</param>
/// <param name="IsActive">Whether it is evaluated.</param>
public sealed record KpiThresholdRuleDto(Guid Id, string KpiCode, string Operator, string? WarningValue, string? CriticalValue, IReadOnlyList<string> Channels, int CooldownMinutes, bool IsActive);
