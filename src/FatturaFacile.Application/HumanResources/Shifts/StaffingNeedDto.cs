// <copyright file="StaffingNeedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>How many people a department needs on a shift type.</summary>
public sealed record StaffingNeedDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the department.</summary>
    public Guid DepartmentId { get; init; }

    /// <summary>Gets the shift type.</summary>
    public Guid ShiftTypeId { get; init; }

    /// <summary>Gets the kind of day (weekday, weekend or holiday).</summary>
    public string DayKind { get; init; } = string.Empty;

    /// <summary>Gets the people needed.</summary>
    public int RequiredCount { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public DateOnly ValidFrom { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public DateOnly? ValidTo { get; init; }
}
