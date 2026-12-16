// <copyright file="GetComplianceReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Compliance;

/// <summary>Builds the disclosure of the derivatives of a year. The values are the text of the query string, checked by the validator.</summary>
public sealed record GetComplianceReportQuery : IQuery<ComplianceReportDto>
{
    /// <summary>Gets the year, 2000 to 2100; the current year when absent.</summary>
    public string? Year { get; init; }

    /// <summary>Gets the jurisdiction, CH or IT; that of the company when absent.</summary>
    public string? Jurisdiction { get; init; }
}
