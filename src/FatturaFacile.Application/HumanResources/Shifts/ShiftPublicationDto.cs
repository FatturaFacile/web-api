// <copyright file="ShiftPublicationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>A publication of the plan to the employees.</summary>
public sealed record ShiftPublicationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the first day of the period.</summary>
    public DateOnly PeriodFrom { get; init; }

    /// <summary>Gets the last day of the period.</summary>
    public DateOnly PeriodTo { get; init; }

    /// <summary>Gets the department the publication is limited to.</summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>Gets the shifts published.</summary>
    public int ShiftCount { get; init; }

    /// <summary>Gets the employees who received shifts.</summary>
    public int EmployeeCount { get; init; }

    /// <summary>Gets the findings of the working time rules.</summary>
    public IReadOnlyList<ShiftViolationDto> Violations { get; init; } = [];

    /// <summary>Gets the reason given to publish despite blocking findings.</summary>
    public string? AcknowledgementReason { get; init; }

    /// <summary>Gets the user who published.</summary>
    public Guid? PublishedBy { get; init; }

    /// <summary>Gets the instant of the publication, in UTC.</summary>
    public string PublishedAt { get; init; } = string.Empty;
}
