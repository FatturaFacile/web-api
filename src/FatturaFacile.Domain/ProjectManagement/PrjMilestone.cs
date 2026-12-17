// <copyright file="PrjMilestone.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>A milestone of a project (table "prj_milestones").</summary>
public sealed class PrjMilestone : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the phase.</summary>
    public Guid? PhaseId { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the date.</summary>
    public DateOnly MilestoneDate { get; set; }

    /// <summary>Gets or sets the billing percentage of the contract value.</summary>
    public decimal BillingPercentage { get; set; }

    /// <summary>Gets or sets the billing amount.</summary>
    public decimal BillingAmount { get; set; }

    /// <summary>Gets or sets a value indicating whether the milestone was reached.</summary>
    public bool IsCompleted { get; set; }

    /// <summary>Gets or sets when the milestone was reached.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>Gets or sets a value indicating whether the milestone is on an invoice.</summary>
    public bool IsBilled { get; set; }

    /// <summary>Gets or sets the invoice.</summary>
    public Guid? InvoiceId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
