// <copyright file="QualityProcedureKpiDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Kpis;

/// <summary>The procedures.</summary>
public sealed record QualityProcedureKpiDto
{
    /// <summary>Gets the approved procedures.</summary>
    public int Approved { get; init; }

    /// <summary>Gets the procedures waiting for approval.</summary>
    public int PendingApproval { get; init; }

    /// <summary>Gets the approved procedures past the review date.</summary>
    public int ReviewOverdue { get; init; }
}
