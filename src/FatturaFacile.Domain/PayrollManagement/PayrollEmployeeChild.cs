// <copyright file="PayrollEmployeeChild.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>A child of an employee, the basis of the child allowances (Laravel "payroll_employee_children").</summary>
public sealed class PayrollEmployeeChild : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the first name.</summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>Gets or sets the last name.</summary>
    public string? LastName { get; set; }

    /// <summary>Gets or sets the date of birth.</summary>
    public DateOnly DateOfBirth { get; set; }

    /// <summary>Gets or sets a value indicating whether the child is in education.</summary>
    public bool InEducation { get; set; }

    /// <summary>Gets or sets the day the education ends.</summary>
    public DateOnly? EducationEndDate { get; set; }

    /// <summary>Gets or sets a value indicating whether the child counts for the allowances.</summary>
    public bool AllowanceEligible { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
