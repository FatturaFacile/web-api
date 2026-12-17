// <copyright file="PositionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>A position.</summary>
public sealed record PositionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the job title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the department.</summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>Gets the job grade.</summary>
    public Guid? JobGradeId { get; init; }

    /// <summary>Gets the position reported to.</summary>
    public Guid? ReportsToPositionId { get; init; }

    /// <summary>Gets the budgeted headcount.</summary>
    public int HeadcountBudget { get; init; }

    /// <summary>Gets a value indicating whether the role is critical.</summary>
    public bool IsCriticalRole { get; init; }

    /// <summary>Gets the successor.</summary>
    public Guid? SuccessorEmployeeId { get; init; }

    /// <summary>Gets the readiness of the successor.</summary>
    public string? ReadinessLevel { get; init; }

    /// <summary>Gets a value indicating whether the position is in use.</summary>
    public bool IsActive { get; init; }
}
