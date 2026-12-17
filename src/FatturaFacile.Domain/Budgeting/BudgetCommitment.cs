// <copyright file="BudgetCommitment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Budgeting;

/// <summary>The budget a requisition or purchase order has taken before it is booked: net of tax, in the budget currency.</summary>
public sealed class BudgetCommitment : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the document type.</summary>
    public string SourceType { get; set; } = BudgetSourceTypes.Requisition;

    /// <summary>Gets or sets the document.</summary>
    public Guid SourceId { get; set; }

    /// <summary>Gets or sets the document number.</summary>
    public string? SourceNumber { get; set; }

    /// <summary>Gets or sets the requisition a purchase order comes from.</summary>
    public Guid? ParentSourceId { get; set; }

    /// <summary>Gets or sets the account.</summary>
    public Guid? AccountId { get; set; }

    /// <summary>Gets or sets the cost center.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid? ProjectId { get; set; }

    /// <summary>Gets or sets the fiscal year.</summary>
    public int FiscalYear { get; set; }

    /// <summary>Gets or sets the period within the governing budget.</summary>
    public int? Period { get; set; }

    /// <summary>Gets or sets the date of the document.</summary>
    public DateOnly CommitmentDate { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the committed amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the part received or invoiced.</summary>
    public decimal ConsumedAmount { get; set; }

    /// <summary>Gets or sets the part taken over by purchase orders.</summary>
    public decimal ReleasedAmount { get; set; }

    /// <summary>Gets or sets the status (see <see cref="BudgetCommitmentStatuses"/>).</summary>
    public string Status { get; set; } = BudgetCommitmentStatuses.Open;

    /// <summary>Gets or sets why it was released.</summary>
    public string? ReleaseReason { get; set; }

    /// <summary>Gets or sets when it stopped being open.</summary>
    public DateTime? ClosedAt { get; set; }

    /// <summary>Gets what is still committed, never below zero.</summary>
    public decimal OpenAmount =>
        string.Equals(Status, BudgetCommitmentStatuses.Open, StringComparison.Ordinal) ? Math.Max(0m, Amount - ConsumedAmount - ReleasedAmount) : 0m;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
