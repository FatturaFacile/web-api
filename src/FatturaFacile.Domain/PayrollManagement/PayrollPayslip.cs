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

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
