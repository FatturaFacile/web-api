// <copyright file="EmployeeLifecycleEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Lifecycle;

/// <summary>An entry of the employment history.</summary>
public sealed record EmployeeLifecycleEventDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the kind of event.</summary>
    public string EventType { get; init; } = string.Empty;

    /// <summary>Gets the effective date.</summary>
    public DateOnly EffectiveDate { get; init; }

    /// <summary>Gets the status before.</summary>
    public string? FromStatus { get; init; }

    /// <summary>Gets the status after.</summary>
    public string ToStatus { get; init; } = string.Empty;

    /// <summary>Gets the department before.</summary>
    public Guid? FromDepartmentId { get; init; }

    /// <summary>Gets the department after.</summary>
    public Guid? ToDepartmentId { get; init; }

    /// <summary>Gets the position before.</summary>
    public Guid? FromPositionId { get; init; }

    /// <summary>Gets the position after.</summary>
    public Guid? ToPositionId { get; init; }

    /// <summary>Gets the job grade before.</summary>
    public Guid? FromJobGradeId { get; init; }

    /// <summary>Gets the job grade after.</summary>
    public Guid? ToJobGradeId { get; init; }

    /// <summary>Gets the salary before.</summary>
    public decimal? FromSalary { get; init; }

    /// <summary>Gets the salary after.</summary>
    public decimal? ToSalary { get; init; }

    /// <summary>Gets the reason.</summary>
    public string? Reason { get; init; }

    /// <summary>Gets the user who started the change.</summary>
    public Guid? InitiatedByUserId { get; init; }
}
