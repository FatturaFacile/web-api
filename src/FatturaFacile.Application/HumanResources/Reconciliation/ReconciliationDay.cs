// <copyright file="ReconciliationDay.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>A day of the working time of an employee, as the reconciliation rules read it.</summary>
/// <param name="Date">The local day.</param>
/// <param name="PlannedMinutes">The minutes the employee is scheduled to work.</param>
/// <param name="WorkedMinutes">The minutes worked.</param>
/// <param name="Absence">The absence that covers the day.</param>
/// <param name="RestBeforeMinutes">The rest before the first entry of the day.</param>
/// <param name="BreakMinutes">The break taken.</param>
/// <param name="FirstIn">The first entry, in local time.</param>
/// <param name="LastOut">The last exit, in local time.</param>
public sealed record ReconciliationDay(
    DateOnly Date,
    int PlannedMinutes,
    int WorkedMinutes,
    string? Absence,
    int? RestBeforeMinutes,
    int BreakMinutes,
    DateTime? FirstIn,
    DateTime? LastOut);
