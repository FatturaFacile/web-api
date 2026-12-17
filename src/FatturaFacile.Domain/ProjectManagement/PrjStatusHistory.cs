// <copyright file="PrjStatusHistory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>A change of status of a project (table "prj_status_history").</summary>
public sealed class PrjStatusHistory : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the previous status.</summary>
    public string FromStatus { get; set; } = string.Empty;

    /// <summary>Gets or sets the new status.</summary>
    public string ToStatus { get; set; } = string.Empty;

    /// <summary>Gets or sets the reason.</summary>
    public string? ChangeReason { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
