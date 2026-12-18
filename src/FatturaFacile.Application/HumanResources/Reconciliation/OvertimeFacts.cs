// <copyright file="OvertimeFacts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>The overtime figures of an employee for a month, which the overtime rules of the reconciliation read.</summary>
/// <param name="Jurisdiction">The jurisdiction (CH or IT).</param>
/// <param name="Tiers">The overtime of the month by rule.</param>
/// <param name="TargetSurplusMinutes">The minutes worked over the daily target.</param>
/// <param name="StatutoryYearMinutes">The statutory overtime of the year so far.</param>
/// <param name="StatutoryCapMinutes">The statutory overtime cap of the year.</param>
/// <param name="YearToDateMinutes">The overtime of the year so far, worked out for Italy only.</param>
public sealed record OvertimeFacts(
    string Jurisdiction,
    IReadOnlyList<OvertimeTierDto> Tiers,
    int TargetSurplusMinutes,
    int StatutoryYearMinutes,
    int StatutoryCapMinutes,
    int? YearToDateMinutes)
{
    /// <summary>Gets the overtime of the month, in minutes.</summary>
    public int MonthMinutes => Tiers.Sum(x => x.Minutes);
}
