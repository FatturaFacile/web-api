// <copyright file="ConsortiumRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.InventoryOptimization;

/// <summary>The consortium run.</summary>
public sealed class ConsortiumRun : OptimizationRecord
{
    /// <summary>Gets or sets the consortium id.</summary>
    public Guid ConsortiumId { get; set; }

    /// <summary>Gets or sets the run date.</summary>
    public DateOnly RunDate { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = OptimizationVocabulary.RunDraft;

    /// <summary>Gets or sets the allocation method.</summary>
    public string AllocationMethod { get; set; } = OptimizationVocabulary.ByQuantity;

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the items count.</summary>
    public int ItemsCount { get; set; }

    /// <summary>Gets or sets the members count.</summary>
    public int MembersCount { get; set; }

    /// <summary>Gets or sets the total quantity.</summary>
    public decimal TotalQuantity { get; set; }

    /// <summary>Gets or sets the base amount.</summary>
    public decimal BaseAmount { get; set; }

    /// <summary>Gets or sets the total amount.</summary>
    public decimal TotalAmount { get; set; }

    /// <summary>Gets or sets the savings amount.</summary>
    public decimal SavingsAmount { get; set; }

    /// <summary>Gets or sets the purchase requisition id.</summary>
    public Guid? PurchaseRequisitionId { get; set; }

    /// <summary>Gets or sets the purchase requisition number.</summary>
    public string? PurchaseRequisitionNumber { get; set; }

    /// <summary>Gets or sets the approved by.</summary>
    public Guid? ApprovedBy { get; set; }

    /// <summary>Gets or sets the approved at.</summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>Gets or sets the ordered at.</summary>
    public DateTime? OrderedAt { get; set; }
}
