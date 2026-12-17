// <copyright file="EmploymentContract.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>An employment contract of an employee.</summary>
public sealed class EmploymentContract : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the contract number, unique within the tenant.</summary>
    public string ContractNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the contract type.</summary>
    public string ContractType { get; set; } = "permanent";

    /// <summary>Gets or sets the job title.</summary>
    public string JobTitle { get; set; } = string.Empty;

    /// <summary>Gets or sets the job grade.</summary>
    public Guid? JobGradeId { get; set; }

    /// <summary>Gets or sets the first day of the contract.</summary>
    public DateOnly StartDate { get; set; }

    /// <summary>Gets or sets the last day of the contract.</summary>
    public DateOnly? EndDate { get; set; }

    /// <summary>Gets or sets the end of the probation period.</summary>
    public DateOnly? ProbationEndDate { get; set; }

    /// <summary>Gets or sets the contractual weekly hours.</summary>
    public decimal WeeklyHours { get; set; } = 40m;

    /// <summary>Gets or sets the full-time equivalent percentage.</summary>
    public decimal FtePercentage { get; set; } = 100m;

    /// <summary>Gets or sets the gross annual salary.</summary>
    public decimal BaseAnnualSalary { get; set; }

    /// <summary>Gets or sets the gross hourly rate.</summary>
    public decimal HourlyRate { get; set; }

    /// <summary>Gets or sets the hourly cost including employer contributions.</summary>
    public decimal LoadedHourlyCost { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the contract status.</summary>
    public string Status { get; set; } = "active";

    /// <summary>Gets or sets a value indicating whether this is the contract in force.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
