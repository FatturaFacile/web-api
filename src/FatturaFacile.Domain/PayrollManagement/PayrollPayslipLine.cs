// <copyright file="PayrollPayslipLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>A line of a payslip: a wage type with its amount; deductions are negative.</summary>
public sealed class PayrollPayslipLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the payslip.</summary>
    public Guid PayslipId { get; set; }

    /// <summary>Gets or sets the wage type code.</summary>
    public string WageTypeCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the amount; deductions are negative.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the kind of the line (see <see cref="PayrollPayslipLineKinds"/>).</summary>
    public string Kind { get; set; } = PayrollPayslipLineKinds.Earning;

    /// <summary>Gets or sets the quantity (hours or days).</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the rate of a unit.</summary>
    public decimal Rate { get; set; }

    /// <summary>Gets or sets the box of the salary certificate the line goes to.</summary>
    public string? CertificateBox { get; set; }

    /// <summary>Gets or sets the position of the line on the payslip.</summary>
    public int SortOrder { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
