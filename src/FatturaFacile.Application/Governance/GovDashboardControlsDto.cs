// <copyright file="GovDashboardControlsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>The control figures.</summary>
/// <param name="Active">The active controls.</param>
/// <param name="TestOverdue">Active controls past their test date.</param>
/// <param name="NeverTested">Active controls never tested.</param>
/// <param name="TestsInPeriod">The tests of the period.</param>
/// <param name="TestsByResult">The tests of the period by result.</param>
/// <param name="PassRate">The percentage of passed tests; null without tests.</param>
/// <param name="PassRateMonths">The months counted.</param>
public sealed record GovDashboardControlsDto(
    int Active,
    int TestOverdue,
    int NeverTested,
    int TestsInPeriod,
    IReadOnlyDictionary<string, int> TestsByResult,
    decimal? PassRate,
    int PassRateMonths);
