// <copyright file="QmcSeverityCountsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.Kpis;

/// <summary>Open non-conformities by severity.</summary>
public sealed record QmcSeverityCountsDto
{
    /// <summary>Gets the minor ones.</summary>
    public int Minor { get; init; }

    /// <summary>Gets the major ones.</summary>
    public int Major { get; init; }

    /// <summary>Gets the critical ones.</summary>
    public int Critical { get; init; }
}
