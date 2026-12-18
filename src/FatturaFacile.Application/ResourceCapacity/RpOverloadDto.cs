// <copyright file="RpOverloadDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>The weeks in which an employee is booked above the net capacity.</summary>
/// <param name="IsOverloaded">Whether any week is overloaded.</param>
/// <param name="PeakLoadPercent">The highest weekly load, in percent.</param>
/// <param name="Weeks">The overloaded weeks.</param>
public sealed record RpOverloadDto(bool IsOverloaded, decimal PeakLoadPercent, IReadOnlyList<RpOverloadWeekDto> Weeks)
{
    /// <summary>Gets the report of an employee that is not planned.</summary>
    public static RpOverloadDto Empty { get; } = new(IsOverloaded: false, 0m, []);
}
