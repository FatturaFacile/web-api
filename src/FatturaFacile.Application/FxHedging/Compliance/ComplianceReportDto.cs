// <copyright file="ComplianceReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Compliance;

/// <summary>The OIC 32 (Nota Integrativa) or Swiss GAAP FER 27 disclosure of the derivatives at the end of a year.</summary>
public sealed record ComplianceReportDto
{
    /// <summary>Gets the year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the jurisdiction.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the accounting standard, OIC32 or FER27.</summary>
    public string Standard { get; init; } = string.Empty;

    /// <summary>Gets the reporting currency.</summary>
    public string ReportingCurrency { get; init; } = string.Empty;

    /// <summary>Gets the structured data of the notes; the keys depend on the standard.</summary>
    public IReadOnlyDictionary<string, object?> Disclosure { get; init; } = new Dictionary<string, object?>(StringComparer.Ordinal);

    /// <summary>Gets the safe harbour findings and rates of the year.</summary>
    public required SafeHarbourSummaryDto SafeHarbour { get; init; }
}
