// <copyright file="PrjBaselineBudget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>A version of the baseline budget of a project: contract revenue, target margin and tolerance (control tower).</summary>
public sealed class PrjBaselineBudget : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the version.</summary>
    public int VersionNumber { get; set; }

    /// <summary>Gets or sets the contracted revenue.</summary>
    public decimal ContractedRevenueAmount { get; set; }

    /// <summary>Gets or sets the target gross margin in percent.</summary>
    public decimal TargetGrossMarginPct { get; set; }

    /// <summary>Gets or sets the tolerance over the budget in percent.</summary>
    public decimal TolerancePct { get; set; }

    /// <summary>Gets or sets the work in progress method.</summary>
    public string WipMethod { get; set; } = PrjLedgerVocabulary.PocCostToCost;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = "draft";

    /// <summary>Gets or sets when the version was locked.</summary>
    public DateTime? LockedAt { get; set; }

    /// <summary>Gets or sets who created it.</summary>
    public Guid? AuthorUserId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
