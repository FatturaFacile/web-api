// <copyright file="ExpenseClaimDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>An expense report; the lists are only filled when the whole report is shown.</summary>
public sealed record ExpenseClaimDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the report number.</summary>
    public string ReportNumber { get; init; } = string.Empty;

    /// <summary>Gets the title.</summary>
    public string? Title { get; init; }

    /// <summary>Gets the employee the report is for.</summary>
    public Guid? EmployeeId { get; init; }

    /// <summary>Gets the person who claims the expenses.</summary>
    public ExpenseEmployeeDto? Employee { get; init; }

    /// <summary>Gets the user who owns the report.</summary>
    public Guid UserId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the company.</summary>
    public Guid? CompanyId { get; init; }

    /// <summary>Gets the fiscal jurisdiction.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the first day of the period.</summary>
    public DateOnly PeriodStart { get; init; }

    /// <summary>Gets the last day of the period.</summary>
    public DateOnly PeriodEnd { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the total.</summary>
    public decimal TotalAmount { get; init; }

    /// <summary>Gets the approved amount.</summary>
    public decimal ApprovedAmount { get; init; }

    /// <summary>Gets the reimbursable amount.</summary>
    public decimal ReimbursableAmount { get; init; }

    /// <summary>Gets the non-reimbursable amount.</summary>
    public decimal NonReimbursableAmount { get; init; }

    /// <summary>Gets the taxable amount.</summary>
    public decimal TaxableAmount { get; init; }

    /// <summary>Gets when the report was submitted.</summary>
    public DateTime? SubmittedAt { get; init; }

    /// <summary>Gets who approved the report.</summary>
    public Guid? ApprovedBy { get; init; }

    /// <summary>Gets when the report was approved.</summary>
    public DateTime? ApprovedAt { get; init; }

    /// <summary>Gets the reason of the rejection.</summary>
    public string? RejectionReason { get; init; }

    /// <summary>Gets when the report was posted.</summary>
    public DateTime? PostedAt { get; init; }

    /// <summary>Gets when the report was reimbursed.</summary>
    public DateTime? ReimbursedAt { get; init; }

    /// <summary>Gets the number of lines with a policy violation.</summary>
    public int ViolationsCount { get; init; }

    /// <summary>Gets the number of lines with a blocking policy violation.</summary>
    public int BlockingViolationsCount { get; init; }

    /// <summary>Gets what the current user can do.</summary>
    public ExpenseClaimAbilitiesDto? Abilities { get; init; }

    /// <summary>Gets the lines.</summary>
    public IReadOnlyList<ExpenseClaimLineDto>? Lines { get; init; }

    /// <summary>Gets the per-diem allowances.</summary>
    public IReadOnlyList<ExpenseClaimPerDiemDto>? PerDiems { get; init; }

    /// <summary>Gets the history.</summary>
    public IReadOnlyList<ExpenseClaimAuditDto>? Audit { get; init; }

    /// <summary>Gets the payouts.</summary>
    public IReadOnlyList<ExpenseClaimPayoutDto>? Payouts { get; init; }
}
