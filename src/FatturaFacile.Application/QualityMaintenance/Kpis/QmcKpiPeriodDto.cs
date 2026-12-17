// <copyright file="QmcKpiPeriodDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.Kpis;

/// <summary>The reporting period.</summary>
public sealed record QmcKpiPeriodDto
{
    /// <summary>Gets the first day.</summary>
    public DateOnly From { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly To { get; init; }
}
