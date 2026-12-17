// <copyright file="Area10EamDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Kpis;

/// <summary>The maintenance side of the dashboard.</summary>
public sealed record Area10EamDto
{
    /// <summary>Gets the preventive work orders completed by their date.</summary>
    public decimal? PmCompliancePercent { get; init; }

    /// <summary>Gets the mean time to repair.</summary>
    public decimal? MttrHours { get; init; }

    /// <summary>Gets the mean time between failures.</summary>
    public decimal? MtbfDays { get; init; }

    /// <summary>Gets the open corrective and emergency work orders.</summary>
    public int OpenBreakdownWorkOrders { get; init; }

    /// <summary>Gets the cost of the completed work orders.</summary>
    public string TotalMaintenanceCost { get; init; } = string.Empty;
}
