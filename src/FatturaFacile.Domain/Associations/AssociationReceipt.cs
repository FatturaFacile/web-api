// <copyright file="AssociationReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// A numbered receipt with a frozen, protected copy of the holder data ("assoc_receipts").
/// </summary>
public sealed class AssociationReceipt : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the receipt number.</summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>Gets or sets the fiscal year.</summary>
    public int FiscalYear { get; set; }

    /// <summary>Gets or sets the number within the year.</summary>
    public int SequentialNumber { get; set; }

    /// <summary>Gets or sets the receipt kind ("simple" or "full").</summary>
    public string Kind { get; set; } = "simple";

    /// <summary>Gets or sets the member identifier.</summary>
    public Guid MemberId { get; set; }

    /// <summary>Gets or sets the issue date.</summary>
    public DateOnly IssuedOn { get; set; }

    /// <summary>Gets or sets the amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the protected holder data.</summary>
    public string HolderProtected { get; set; } = string.Empty;

    /// <summary>Gets or sets the cancellation time.</summary>
    public DateTime? CancelledAt { get; set; }

    /// <summary>Gets or sets the cancellation reason.</summary>
    public string? CancellationReason { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
