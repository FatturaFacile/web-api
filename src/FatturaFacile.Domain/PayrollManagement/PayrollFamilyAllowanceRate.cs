// <copyright file="PayrollFamilyAllowanceRate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>The monthly family allowances of a canton by validity date.</summary>
public sealed class PayrollFamilyAllowanceRate : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the canton code.</summary>
    public string Canton { get; set; } = string.Empty;

    /// <summary>Gets or sets the first day of validity.</summary>
    public DateOnly ValidFrom { get; set; }

    /// <summary>Gets or sets the monthly child allowance (up to 16 years).</summary>
    public decimal ChildAllowance { get; set; }

    /// <summary>Gets or sets the monthly education allowance (15 to 25 years, in education).</summary>
    public decimal EducationAllowance { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
