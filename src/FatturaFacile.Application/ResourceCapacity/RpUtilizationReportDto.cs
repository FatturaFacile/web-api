// <copyright file="RpUtilizationReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Billable saturation, target against actual, by resource, department or cost center.</summary>
/// <param name="From">The Monday of the first week.</param>
/// <param name="To">The Sunday of the last week.</param>
/// <param name="GroupBy">The grouping.</param>
/// <param name="DefaultTargetPercent">The target of the tenant.</param>
/// <param name="Rows">The lines.</param>
/// <param name="Totals">The total of the lines.</param>
public sealed record RpUtilizationReportDto(
    DateOnly From,
    DateOnly To,
    string GroupBy,
    decimal DefaultTargetPercent,
    IReadOnlyList<RpUtilizationLineDto> Rows,
    RpUtilizationLineDto Totals);
