// <copyright file="QualityKpisDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Kpis;

/// <summary>The indicators of the quality management system.</summary>
public sealed record QualityKpisDto
{
    /// <summary>Gets the reference date.</summary>
    public DateOnly AsOf { get; init; }

    /// <summary>Gets the open non-conformities.</summary>
    public QualityOpenNonconformitiesDto OpenNonconformities { get; init; } = new();

    /// <summary>Gets the actions.</summary>
    public QualityCapaKpiDto Capa { get; init; } = new();

    /// <summary>Gets the effectiveness checks.</summary>
    public QualityEffectivenessKpiDto Effectiveness { get; init; } = new();

    /// <summary>Gets the audits.</summary>
    public QualityAuditKpiDto Audits { get; init; } = new();

    /// <summary>Gets the procedures.</summary>
    public QualityProcedureKpiDto Procedures { get; init; } = new();
}
