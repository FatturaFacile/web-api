// <copyright file="LmIndemnityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>The statutory indemnity and waiting period of an absence: INPS, INAIL and Legge 104 for Italy, IJM/KTG, LAINF/SUVA and IPG/EO for Switzerland.</summary>
public sealed record LmIndemnityDto
{
    /// <summary>Gets the country.</summary>
    public string Country { get; init; } = string.Empty;

    /// <summary>Gets the regime that applies.</summary>
    public string Regime { get; init; } = string.Empty;

    /// <summary>Gets the calendar days of the absence.</summary>
    public int TotalCalendarDays { get; init; }

    /// <summary>Gets the days the employer pays alone (carenza or Wartefrist).</summary>
    public int EmployerWaitingDays { get; init; }

    /// <summary>Gets the share of the pay the employer pays.</summary>
    public decimal EmployerIndemnityPercent { get; init; }

    /// <summary>Gets the days of the first insurer tier.</summary>
    public int Tier1InsurerDays { get; init; }

    /// <summary>Gets the share of the pay of the first insurer tier.</summary>
    public decimal Tier1InsurerPercent { get; init; }

    /// <summary>Gets the days of the second insurer tier.</summary>
    public int Tier2InsurerDays { get; init; }

    /// <summary>Gets the share of the pay of the second insurer tier.</summary>
    public decimal Tier2InsurerPercent { get; init; }

    /// <summary>Gets the notes.</summary>
    public string Notes { get; init; } = string.Empty;
}
