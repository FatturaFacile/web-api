// <copyright file="KpiAlertsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>The rules and the latest breaches.</summary>
/// <param name="Rules">The rules.</param>
/// <param name="Alerts">The latest breaches.</param>
public sealed record KpiAlertsDto(IReadOnlyList<KpiThresholdRuleDto> Rules, IReadOnlyList<KpiAlertDto> Alerts);
