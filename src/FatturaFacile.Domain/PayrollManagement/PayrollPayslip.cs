// <copyright file="PayrollPayslip.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>The payslip of an employee in a payroll run.</summary>
public sealed class PayrollPayslip : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the payroll run.</summary>
    public Guid PayrollRunId { get; set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the calendar year.</summary>
    public int Year { get; set; }

    /// <summary>Gets or sets the month (1-12).</summary>
    public int Month { get; set; }

    /// <summary>Gets or sets the gross salary.</summary>
    public decimal GrossSalary { get; set; }

    /// <summary>Gets or sets the basis of the withholding tax.</summary>
    public decimal WithholdingTaxBasis { get; set; }

    /// <summary>Gets or sets the name of the employee as printed on the payslip; empty when the name of the employee record is used.</summary>
    public string EmployeeName { get; set; } = string.Empty;

    /// <summary>Gets or sets the paid days of the month.</summary>
    public decimal PaidDays { get; set; }

    /// <summary>Gets or sets the basis of the old age and survivors insurance.</summary>
    public decimal AhvBasis { get; set; }

    /// <summary>Gets or sets the basis of the unemployment insurance.</summary>
    public decimal AlvBasis { get; set; }

    /// <summary>Gets or sets the basis of the accident insurance.</summary>
    public decimal UvgBasis { get; set; }

    /// <summary>Gets or sets the basis of the daily sickness allowance insurance.</summary>
    public decimal KtgBasis { get; set; }

    /// <summary>Gets or sets the insured salary of the occupational pension.</summary>
    public decimal BvgInsuredSalary { get; set; }

    /// <summary>Gets or sets the rate of the withholding tax in percent.</summary>
    public decimal WithholdingTaxRatePercent { get; set; }

    /// <summary>Gets or sets the tariff code of the withholding tax.</summary>
    public string? WithholdingTaxCode { get; set; }

    /// <summary>Gets or sets the canton of the withholding tax.</summary>
    public string? WithholdingTaxCanton { get; set; }

    /// <summary>Gets or sets the total of the deductions of the employee.</summary>
    public decimal EmployeeDeductions { get; set; }

    /// <summary>Gets or sets the net salary.</summary>
    public decimal NetSalary { get; set; }

    /// <summary>Gets or sets the amount paid out.</summary>
    public decimal PayoutAmount { get; set; }

    /// <summary>Gets or sets the contributions of the employer.</summary>
    public decimal EmployerContributions { get; set; }

    /// <summary>Gets or sets the warnings of the calculation as a JSON array of codes.</summary>
    public string Warnings { get; set; } = "[]";

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
