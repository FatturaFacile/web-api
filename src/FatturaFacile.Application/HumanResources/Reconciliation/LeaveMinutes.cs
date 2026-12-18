// <copyright file="LeaveMinutes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>The minutes of the working days covered by approved leave, by kind.</summary>
/// <param name="Paid">The paid leave.</param>
/// <param name="Unpaid">The unpaid leave.</param>
/// <param name="Sick">The sick leave.</param>
/// <param name="Accident">The accident leave.</param>
public sealed record LeaveMinutes(int Paid, int Unpaid, int Sick, int Accident)
{
    /// <summary>Gets a value with no leave.</summary>
    public static LeaveMinutes None { get; } = new(0, 0, 0, 0);
}
