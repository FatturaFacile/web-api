// <copyright file="PrjWbsDependency.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>A link between two leaf nodes of the multilevel WBS.</summary>
public sealed class PrjWbsDependency : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the predecessor.</summary>
    public Guid PredecessorNodeId { get; set; }

    /// <summary>Gets or sets the successor.</summary>
    public Guid SuccessorNodeId { get; set; }

    /// <summary>Gets or sets the type of link (FS, SS, FF, SF).</summary>
    public string DependencyType { get; set; } = "FS";

    /// <summary>Gets or sets the lag in working days.</summary>
    public int LagDays { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
