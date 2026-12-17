// <copyright file="QualityAuditKpiDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Kpis;

/// <summary>The audits.</summary>
public sealed record QualityAuditKpiDto
{
    /// <summary>Gets the planned audits.</summary>
    public int Planned { get; init; }

    /// <summary>Gets the audits in progress.</summary>
    public int InProgress { get; init; }

    /// <summary>Gets the planned audits past their date.</summary>
    public int OverduePlanned { get; init; }
}
