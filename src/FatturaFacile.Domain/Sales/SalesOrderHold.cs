// <copyright file="SalesOrderHold.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// A hold on a sales order (table "sales_order_holds"): the credit check puts a hold of type "credit_limit" on an order it
/// does not approve, and a credit manager releases it.
/// </summary>
/// <param name="salesOrderId">The held order.</param>
/// <param name="holdType">The kind of hold.</param>
/// <param name="holdReason">Why the order is held.</param>
/// <param name="placedAt">When the hold was placed.</param>
public sealed class SalesOrderHold(Guid salesOrderId, string holdType, string holdReason, DateTime placedAt) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the held order.
    /// </summary>
    public Guid SalesOrderId { get; } = salesOrderId;

    /// <summary>
    /// Gets the kind of hold.
    /// </summary>
    public string HoldType { get; } = holdType;

    /// <summary>
    /// Gets the status, one of <see cref="CreditStatuses.HoldActive"/> and <see cref="CreditStatuses.HoldReleased"/>.
    /// </summary>
    public string Status { get; private set; } = CreditStatuses.HoldActive;

    /// <summary>
    /// Gets why the order is held.
    /// </summary>
    public string HoldReason { get; } = holdReason;

    /// <summary>
    /// Gets the user who placed the hold.
    /// </summary>
    public Guid? PlacedBy { get; private set; }

    /// <summary>
    /// Gets when the hold was placed.
    /// </summary>
    public DateTime PlacedAt { get; } = placedAt;

    /// <summary>
    /// Gets the user who released the hold.
    /// </summary>
    public Guid? ReleasedBy { get; private set; }

    /// <summary>
    /// Gets when the hold was released.
    /// </summary>
    public DateTime? ReleasedAt { get; private set; }

    /// <summary>
    /// Gets the notes of the release.
    /// </summary>
    public string? ReleaseNotes { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the hold is in force.
    /// </summary>
    public bool IsActive => string.Equals(Status, CreditStatuses.HoldActive, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records who placed the hold.
    /// </summary>
    /// <param name="placedBy">The user, or <see langword="null"/>.</param>
    public void PlacedByUser(Guid? placedBy) => PlacedBy = placedBy;

    /// <summary>
    /// Releases the hold.
    /// </summary>
    /// <param name="at">When.</param>
    /// <param name="by">Who.</param>
    /// <param name="notes">The notes.</param>
    public void Release(DateTime at, Guid? by, string? notes)
    {
        Status = CreditStatuses.HoldReleased;
        ReleasedAt = at;
        ReleasedBy = by;
        ReleaseNotes = notes;
    }
}
