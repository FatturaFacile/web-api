// <copyright file="PrjExpenseReport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ProjectManagement;

/// <summary>The expense report of an employee: itemised lines with receipts, approved by a manager.</summary>
public sealed class PrjExpenseReport : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the employee who spent the money.</summary>
    public Guid EmployeeUserId { get; set; }

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the first day of the period.</summary>
    public DateOnly PeriodStart { get; set; }

    /// <summary>Gets or sets the last day of the period.</summary>
    public DateOnly PeriodEnd { get; set; }

    /// <summary>Gets or sets the currency of the report.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the sum of the lines, in the currency of the report.</summary>
    public decimal TotalAmount { get; set; }

    /// <summary>Gets or sets the part to bill to customers.</summary>
    public decimal BillableAmount { get; set; }

    /// <summary>Gets or sets the part to pay back to the employee.</summary>
    public decimal ReimbursableAmount { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = PrjExpenseVocabulary.Draft;

    /// <summary>Gets or sets when the report was submitted.</summary>
    public DateTime? SubmittedAt { get; set; }

    /// <summary>Gets or sets who approved the report.</summary>
    public Guid? ApprovedBy { get; set; }

    /// <summary>Gets or sets when the report was approved.</summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>Gets or sets who rejected the report.</summary>
    public Guid? RejectedBy { get; set; }

    /// <summary>Gets or sets when the report was rejected.</summary>
    public DateTime? RejectedAt { get; set; }

    /// <summary>Gets or sets why the report was rejected.</summary>
    public string? RejectionReason { get; set; }

    /// <summary>Gets or sets when the reimbursement was paid.</summary>
    public DateTime? PaidAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
