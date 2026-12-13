// <copyright file="ScanOverviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// The figures of the last 24 hours.
/// </summary>
/// <param name="WindowHours">The window.</param>
/// <param name="Scans">The scans.</param>
/// <param name="Success">The accepted ones.</param>
/// <param name="Warnings">The warnings.</param>
/// <param name="Errors">The refusals.</param>
/// <param name="ErrorRate">The percentage of refusals.</param>
/// <param name="AverageLatencyMs">The average processing time.</param>
/// <param name="ByWorkflow">The scans per flow.</param>
/// <param name="DevicesTotal">The active devices.</param>
/// <param name="DevicesOnline">The ones heard from recently.</param>
/// <param name="OpenConflicts">The refused events waiting for a supervisor.</param>
public sealed record ScanOverviewDto(
    int WindowHours,
    int Scans,
    int Success,
    int Warnings,
    int Errors,
    decimal ErrorRate,
    int AverageLatencyMs,
    IReadOnlyDictionary<string, int> ByWorkflow,
    int DevicesTotal,
    int DevicesOnline,
    int OpenConflicts);
