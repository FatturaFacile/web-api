// <copyright file="ExpenseReport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ExpenseManagement;

/// <summary>An expense report of an employee: its lines and allowances, the approval and the reimbursement.</summary>
public sealed class ExpenseReport : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the progressive number (ER-2027-0001).</summary>
    public string ReportNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the title.</summary>
    public string? Title { get; set; }

    /// <summary>Gets or sets the employee record of the claimant.</summary>
    public Guid? EmployeeId { get; set; }

    /// <summary>Gets or sets the user who claims the expenses.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the cost center.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets the jurisdiction (see <see cref="ExpenseJurisdictions"/>).</summary>
    public string Jurisdiction { get; set; } = ExpenseJurisdictions.Italy;

    /// <summary>Gets or sets the first day of the period.</summary>
    public DateOnly PeriodStart { get; set; }

    /// <summary>Gets or sets the last day of the period.</summary>
    public DateOnly PeriodEnd { get; set; }

    /// <summary>Gets or sets the currency of the totals.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the total of the lines and allowances.</summary>
    public decimal TotalAmount { get; set; }

    /// <summary>Gets or sets the approved amount.</summary>
    public decimal ApprovedAmount { get; set; }

    /// <summary>Gets or sets the amount the employee is reimbursed.</summary>
    public decimal ReimbursableAmount { get; set; }

    /// <summary>Gets or sets the amount that is not reimbursed.</summary>
    public decimal NonReimbursableAmount { get; set; }

    /// <summary>Gets or sets the amount that payroll taxes.</summary>
    public decimal TaxableAmount { get; set; }

    /// <summary>Gets or sets the status (see <see cref="ExpenseReportStatuses"/>).</summary>
    public string Status { get; set; } = ExpenseReportStatuses.Draft;

    /// <summary>Gets or sets when the report was submitted.</summary>
    public DateTime? SubmittedAt { get; set; }

    /// <summary>Gets or sets the approver.</summary>
    public Guid? ApprovedBy { get; set; }

    /// <summary>Gets or sets when the report was approved.</summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>Gets or sets the reason of the rejection.</summary>
    public string? RejectionReason { get; set; }

    /// <summary>Gets or sets when the report was posted.</summary>
    public DateTime? PostedAt { get; set; }

    /// <summary>Gets or sets when the employee was reimbursed.</summary>
    public DateTime? ReimbursedAt { get; set; }

    /// <summary>Gets or sets when the report was cancelled.</summary>
    public DateTime? CancelledAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
