// <copyright file="PayrollEmployeeChildDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>A child of an employee as returned to clients.</summary>
public sealed record PayrollEmployeeChildDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the company, none for a shared row.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the first name.</summary>
    public string FirstName { get; init; } = string.Empty;

    /// <summary>Gets the last name.</summary>
    public string? LastName { get; init; }

    /// <summary>Gets the date of birth.</summary>
    public DateOnly DateOfBirth { get; init; }

    /// <summary>Gets a value indicating whether the child is in education.</summary>
    public bool InEducation { get; init; }

    /// <summary>Gets the day the education ends.</summary>
    public DateOnly? EducationEndDate { get; init; }

    /// <summary>Gets a value indicating whether the child counts for the allowances.</summary>
    public bool AllowanceEligible { get; init; }

    /// <summary>Gets the moment the row was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the moment the row was last changed.</summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>Gets a value indicating whether the row is shared by every company.</summary>
    public bool IsGeneric { get; init; }
}
