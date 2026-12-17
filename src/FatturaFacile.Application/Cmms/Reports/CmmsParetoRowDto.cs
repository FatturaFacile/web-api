// <copyright file="CmmsParetoRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Reports;

/// <summary>One bar of the failure Pareto.</summary>
/// <param name="Id">The asset, absent when grouped by cause.</param>
/// <param name="Label">The asset or cause.</param>
/// <param name="Count">The failures.</param>
/// <param name="DowntimeMinutes">The downtime.</param>
/// <param name="CumulativePercentage">The cumulative share of the failures.</param>
public sealed record CmmsParetoRowDto(Guid? Id, string Label, int Count, int DowntimeMinutes, decimal CumulativePercentage);
