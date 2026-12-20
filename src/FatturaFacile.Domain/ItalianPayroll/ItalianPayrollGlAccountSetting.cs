// <copyright file="ItalianPayrollGlAccountSetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ItalianPayroll;

/// <summary>The general ledger account of a role of the monthly payroll entry.</summary>
public sealed class ItalianPayrollGlAccountSetting : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the role, one of <see cref="ItalianPayrollGlRoles"/>.</summary>
    public string Role { get; set; } = string.Empty;

    /// <summary>Gets or sets the ledger account.</summary>
    public Guid AccountId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
