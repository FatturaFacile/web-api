// <copyright file="EmployeeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Employees;

/// <summary>A personnel record; encrypted personal data is never returned.</summary>
public sealed record EmployeeDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the linked user.</summary>
    public Guid? UserId { get; init; }

    /// <summary>Gets the employee number.</summary>
    public string EmployeeNumber { get; init; } = string.Empty;

    /// <summary>Gets the first name.</summary>
    public string FirstName { get; init; } = string.Empty;

    /// <summary>Gets the last name.</summary>
    public string LastName { get; init; } = string.Empty;

    /// <summary>Gets the display name.</summary>
    public string FullName { get; init; } = string.Empty;

    /// <summary>Gets the work e-mail address.</summary>
    public string WorkEmail { get; init; } = string.Empty;

    /// <summary>Gets the department.</summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>Gets the team.</summary>
    public Guid? TeamId { get; init; }

    /// <summary>Gets the business unit.</summary>
    public Guid? BusinessUnitId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the position.</summary>
    public Guid? PositionId { get; init; }

    /// <summary>Gets the job grade.</summary>
    public Guid? JobGradeId { get; init; }

    /// <summary>Gets the manager.</summary>
    public Guid? ManagerId { get; init; }

    /// <summary>Gets the employment status.</summary>
    public string EmploymentStatus { get; init; } = string.Empty;

    /// <summary>Gets the employment type.</summary>
    public string EmploymentType { get; init; } = string.Empty;

    /// <summary>Gets the hiring date.</summary>
    public DateOnly HireDate { get; init; }

    /// <summary>Gets the end of the probation period.</summary>
    public DateOnly? ProbationEndDate { get; init; }

    /// <summary>Gets the termination date.</summary>
    public DateOnly? TerminationDate { get; init; }

    /// <summary>Gets the gross annual salary.</summary>
    public decimal BaseAnnualSalary { get; init; }

    /// <summary>Gets the loaded hourly cost.</summary>
    public decimal HourlyCostRate { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the full-time equivalent ratio.</summary>
    public decimal FteRatio { get; init; }

    /// <summary>Gets the approval status.</summary>
    public string ApprovalStatus { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether a workflow locks the record.</summary>
    public bool IsLocked { get; init; }

    /// <summary>Gets the creation instant.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets a value indicating whether the person is an EU, EEA or Swiss citizen.</summary>
    public bool? IsEuEeaChCitizen { get; init; }

    /// <summary>Gets the current status period.</summary>
    public EmployeeStatusPeriodDto? StatusPeriod { get; init; }
}
