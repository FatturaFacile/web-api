// <copyright file="LmHolidayEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>One holiday of a calendar.</summary>
public sealed record LmHolidayEntryDto
{
    /// <summary>Gets the day, yyyy-MM-dd.</summary>
    public string Date { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the scope (federal, cantonal, national or municipal).</summary>
    public string Scope { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the day is a Sunday.</summary>
    public bool IsSunday { get; init; }

    /// <summary>Gets a value indicating whether only half a day is a holiday.</summary>
    public bool IsHalfDay { get; init; }

    /// <summary>Gets a value indicating whether a Sunday holiday is compensated.</summary>
    public bool PaidCompensationApplicable { get; init; }
}
