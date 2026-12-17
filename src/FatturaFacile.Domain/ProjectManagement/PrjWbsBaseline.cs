// <copyright file="PrjWbsBaseline.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>A frozen snapshot of the WBS of a project.</summary>
public sealed class PrjWbsBaseline : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the sequence number within the project.</summary>
    public int BaselineNumber { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the capture time (UTC).</summary>
    public DateTime CapturedAt { get; set; }

    /// <summary>Gets or sets the author.</summary>
    public Guid? CapturedBy { get; set; }

    /// <summary>Gets or sets the JSON snapshot of totals, nodes and links.</summary>
    public string Snapshot { get; set; } = string.Empty;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
