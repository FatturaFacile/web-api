// <copyright file="CostCenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A cost center (table "cost_centers", Laravel "Modules\GeneralLedger\Models\CostCenter"): an analysis dimension of the journal
/// lines. A center already used by postings is deactivated, never deleted.
/// </summary>
/// <param name="code">The code, unique among the live cost centers of the tenant.</param>
/// <param name="name">The name.</param>
public sealed class CostCenter(string code, string name) : BaseEnterpriseEntity, IAnalysisDimension, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <inheritdoc/>
    public string Code { get; private set; } = CatalogText.Required(code, DimensionRules.CodeMaxLength, nameof(code));

    /// <inheritdoc/>
    public string Name { get; private set; } = CatalogText.Required(name, DimensionRules.NameMaxLength, nameof(name));

    /// <inheritdoc/>
    public bool IsActive { get; private set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <inheritdoc/>
    public void Apply(string? code, string? name, bool? isActive)
    {
        Code = code is null ? Code : CatalogText.Required(code, DimensionRules.CodeMaxLength, nameof(code));
        Name = name is null ? Name : CatalogText.Required(name, DimensionRules.NameMaxLength, nameof(name));
        IsActive = isActive ?? IsActive;
    }
}
