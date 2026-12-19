// <copyright file="PayrollShortTimeClaimLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>The hours and the compensation of an employee in a short-time work claim.</summary>
public sealed class PayrollShortTimeClaimLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the claim.</summary>
    public Guid ClaimId { get; set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the hours the employee had to work in the month.</summary>
    public decimal TargetHours { get; set; }

    /// <summary>Gets or sets the hours the employee worked.</summary>
    public decimal WorkedHours { get; set; }

    /// <summary>Gets or sets the hours of paid absence (holiday, sickness) that are not a loss of work.</summary>
    public decimal AbsenceHours { get; set; }

    /// <summary>Gets or sets the overtime hours that offset the loss of work.</summary>
    public decimal OvertimeHours { get; set; }

    /// <summary>Gets or sets the allowances that are part of the regular salary.</summary>
    public decimal RegularAllowances { get; set; }

    /// <summary>Gets or sets a value indicating whether the employee consented to the short-time work.</summary>
    public bool Consented { get; set; }

    /// <summary>Gets or sets the monthly salary the compensation is based on, capped to the insured maximum.</summary>
    public decimal InsuredSalary { get; set; }

    /// <summary>Gets or sets the hours of work lost.</summary>
    public decimal LostHours { get; set; }

    /// <summary>Gets or sets the hourly wage the compensation is based on.</summary>
    public decimal HourlyWage { get; set; }

    /// <summary>Gets or sets the compensation of the employee.</summary>
    public decimal Compensation { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
