// <copyright file="KpiWidgetAlertDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>A breach raised while computing a widget.</summary>
/// <param name="Severity">"warning" or "critical".</param>
/// <param name="ObservedValue">The value observed.</param>
/// <param name="ThresholdValue">The boundary crossed.</param>
public sealed record KpiWidgetAlertDto(string Severity, decimal ObservedValue, decimal ThresholdValue);
