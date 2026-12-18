// <copyright file="LmCurtailmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>The Swiss vacation curtailment (art. 329b CO) of an employee.</summary>
public sealed record LmCurtailmentDto
{
    /// <summary>Gets a value indicating whether the rule applies to the country.</summary>
    public bool Applicable { get; init; }

    /// <summary>Gets the statutory vacation days.</summary>
    public decimal Art329aBaseEntitlementDays { get; init; }

    /// <summary>Gets the months without reduction.</summary>
    public int GraceMonths { get; init; }

    /// <summary>Gets the days of absence that count.</summary>
    public decimal QualifyingAbsenceDays { get; init; }

    /// <summary>Gets the full months of absence.</summary>
    public int FullAbsenceMonths { get; init; }

    /// <summary>Gets the months that reduce the vacation.</summary>
    public int ReducibleMonths { get; init; }

    /// <summary>Gets the reduction as a fraction of twelfths.</summary>
    public string ReductionFraction { get; init; } = string.Empty;

    /// <summary>Gets the days taken off.</summary>
    public decimal ReductionDays { get; init; }

    /// <summary>Gets the vacation days left.</summary>
    public decimal NetEntitlementDays { get; init; }

    /// <summary>Gets a value indicating whether the reduction was written to the accrual ledger.</summary>
    public bool AppliedToLedger { get; init; }
}
