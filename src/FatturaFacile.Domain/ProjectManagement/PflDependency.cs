// <copyright file="PflDependency.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>A link between two WBS nodes of a portfolio project.</summary>
public sealed class PflDependency : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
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

    /// <summary>Gets or sets the type: FS, SS, FF or SF.</summary>
    public string DependencyType { get; set; } = PflVocabulary.FinishToStart;

    /// <summary>Gets or sets the lag, negative for a lead.</summary>
    public int LagDays { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
