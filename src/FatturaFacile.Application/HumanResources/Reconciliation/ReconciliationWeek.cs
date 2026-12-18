// <copyright file="ReconciliationWeek.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>A week of the working time of an employee, as the weekly limit rule reads it.</summary>
/// <param name="WeekStart">The Monday of the week.</param>
/// <param name="WorkedMinutes">The minutes worked.</param>
/// <param name="LegalMaximumMinutes">The legal weekly maximum.</param>
public sealed record ReconciliationWeek(DateOnly WeekStart, int WorkedMinutes, int LegalMaximumMinutes);
