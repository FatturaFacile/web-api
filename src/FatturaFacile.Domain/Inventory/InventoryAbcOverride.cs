// <copyright file="InventoryAbcOverride.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// The audit row of a manual ABC class decision (table "inventory_abc_overrides").
/// </summary>
/// <param name="stockItemId">The stock item.</param>
/// <param name="previousClass">The class before the decision.</param>
/// <param name="newClass">The class set by hand, or <see langword="null"/> when the manual class was released.</param>
/// <param name="reason">The reason (at most 500 characters).</param>
/// <param name="setBy">The user that took the decision.</param>
/// <param name="setAt">When the decision was taken.</param>
public sealed class InventoryAbcOverride(Guid stockItemId, string? previousClass, string? newClass, string reason, Guid? setBy, DateTime setAt) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of a reason.
    /// </summary>
    public const int ReasonMaxLength = 500;

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the stock item.
    /// </summary>
    public Guid StockItemId { get; } = stockItemId;

    /// <summary>
    /// Gets the class before the decision.
    /// </summary>
    public string? PreviousClass { get; } = previousClass;

    /// <summary>
    /// Gets the class after the decision.
    /// </summary>
    public string? NewClass { get; } = newClass;

    /// <summary>
    /// Gets the reason.
    /// </summary>
    public string Reason { get; } = reason;

    /// <summary>
    /// Gets the user that took the decision.
    /// </summary>
    public Guid? SetBy { get; } = setBy;

    /// <summary>
    /// Gets when the decision was taken.
    /// </summary>
    public DateTime SetAt { get; } = setAt;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
