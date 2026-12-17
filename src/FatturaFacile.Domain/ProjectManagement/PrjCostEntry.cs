// <copyright file="PrjCostEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>A cost booked on a project (table "prj_cost_entries").</summary>
public sealed class PrjCostEntry : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid ProjectId { get; set; }

    /// <summary>Gets or sets the phase.</summary>
    public Guid? PhaseId { get; set; }

    /// <summary>Gets or sets the task.</summary>
    public Guid? TaskId { get; set; }

    /// <summary>Gets or sets the kind of source document.</summary>
    public string CostSourceType { get; set; } = string.Empty;

    /// <summary>Gets or sets the source document.</summary>
    public Guid CostSourceId { get; set; }

    /// <summary>Gets or sets the cost category.</summary>
    public string CostCategory { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the quantity.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the unit of measure.</summary>
    public string Uom { get; set; } = string.Empty;

    /// <summary>Gets or sets the unit cost.</summary>
    public decimal UnitCost { get; set; }

    /// <summary>Gets or sets the cost.</summary>
    public decimal TotalCost { get; set; }

    /// <summary>Gets or sets a value indicating whether it is charged to the customer.</summary>
    public bool IsBillable { get; set; }

    /// <summary>Gets or sets the invoice that charged it.</summary>
    public Guid? InvoiceId { get; set; }

    /// <summary>Gets or sets the day the cost was incurred.</summary>
    public DateOnly IncurredDate { get; set; }

    /// <summary>Gets or sets the approval status.</summary>
    public string ApprovalStatus { get; set; } = string.Empty;

    /// <summary>Gets or sets why it was rejected.</summary>
    public string? RejectionReason { get; set; }

    /// <summary>Gets or sets who decided.</summary>
    public Guid? ApprovedBy { get; set; }

    /// <summary>Gets or sets when it was decided.</summary>
    public DateTime? ApprovedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
