// <copyright file="TransferDiscrepancy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// Units of a transfer order line that did not arrive in good condition (table "transfer_discrepancies"). They stay on the transit bin
/// until a manager writes them off, returns them to the origin or claims them from the carrier.
/// </summary>
/// <param name="transferOrderId">The order.</param>
/// <param name="transferOrderLineId">The line.</param>
/// <param name="stockItemId">The item.</param>
/// <param name="discrepancyQty">The units missing or damaged.</param>
/// <param name="shortageQty">The units that never arrived.</param>
/// <param name="damageQty">The units that arrived damaged.</param>
/// <param name="discrepancyReason">The reason, if any.</param>
public sealed class TransferDiscrepancy(Guid transferOrderId, Guid transferOrderLineId, Guid stockItemId, decimal discrepancyQty, decimal shortageQty, decimal damageQty, string? discrepancyReason)
    : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The status of a discrepancy that waits for a manager.
    /// </summary>
    public const string PendingApproval = "pending_approval";

    /// <summary>
    /// The status of a discrepancy written off.
    /// </summary>
    public const string ApprovedWriteOff = "approved_write_off";

    /// <summary>
    /// The status of a discrepancy claimed from the carrier.
    /// </summary>
    public const string CarrierClaim = "carrier_claim";

    /// <summary>
    /// The status of a discrepancy sent back to the origin.
    /// </summary>
    public const string ReturnedToOrigin = "returned_to_origin";

    /// <summary>
    /// The resolutions a manager can pick for a pending discrepancy.
    /// </summary>
    public static readonly IReadOnlyList<string> Resolutions = [ApprovedWriteOff, CarrierClaim, ReturnedToOrigin];

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the order.
    /// </summary>
    public Guid TransferOrderId { get; } = transferOrderId;

    /// <summary>
    /// Gets the line.
    /// </summary>
    public Guid TransferOrderLineId { get; } = transferOrderLineId;

    /// <summary>
    /// Gets the item.
    /// </summary>
    public Guid StockItemId { get; } = stockItemId;

    /// <summary>
    /// Gets the units missing or damaged.
    /// </summary>
    public decimal DiscrepancyQty { get; } = discrepancyQty;

    /// <summary>
    /// Gets the units that never arrived.
    /// </summary>
    public decimal ShortageQty { get; } = shortageQty;

    /// <summary>
    /// Gets the units that arrived damaged.
    /// </summary>
    public decimal DamageQty { get; } = damageQty;

    /// <summary>
    /// Gets the reason, if any.
    /// </summary>
    public string? DiscrepancyReason { get; } = discrepancyReason;

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status { get; private set; } = PendingApproval;

    /// <summary>
    /// Gets the manager that resolved the discrepancy, if any.
    /// </summary>
    public Guid? ResolvedBy { get; private set; }

    /// <summary>
    /// Gets when the discrepancy was resolved (UTC).
    /// </summary>
    public DateTime? ResolvedAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records the decision of a manager.
    /// </summary>
    /// <param name="resolution">The new status.</param>
    /// <param name="userId">The manager.</param>
    /// <param name="at">When (UTC).</param>
    public void Resolve(string resolution, Guid? userId, DateTime at)
    {
        Status = resolution;
        ResolvedBy = userId;
        ResolvedAt = at;
    }
}
