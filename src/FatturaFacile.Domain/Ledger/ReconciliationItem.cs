// <copyright file="ReconciliationItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// An item of a reconciliation run (Laravel "ReconciliationItem", table "reconciliation_items"): the summary line the run keeps.
/// </summary>
/// <param name="reconciliationRunId">The run.</param>
/// <param name="itemReference">The reference of the item.</param>
/// <param name="itemAmount">The amount of the item.</param>
/// <param name="varianceAmount">The variance of the item.</param>
/// <param name="isMatched">Whether the item is matched.</param>
/// <param name="matchType">How the item was matched.</param>
public sealed class ReconciliationItem(
    Guid reconciliationRunId,
    string itemReference,
    decimal itemAmount,
    decimal varianceAmount,
    bool isMatched,
    string matchType) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the reference.
    /// </summary>
    public const int ReferenceMaxLength = 100;

    /// <summary>
    /// Gets the tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the run.
    /// </summary>
    public Guid ReconciliationRunId { get; } = reconciliationRunId;

    /// <summary>
    /// Gets the reference of the item.
    /// </summary>
    public string ItemReference { get; } = itemReference;

    /// <summary>
    /// Gets the amount of the item.
    /// </summary>
    public decimal ItemAmount { get; } = itemAmount;

    /// <summary>
    /// Gets the variance of the item.
    /// </summary>
    public decimal VarianceAmount { get; } = varianceAmount;

    /// <summary>
    /// Gets a value indicating whether the item is matched.
    /// </summary>
    public bool IsMatched { get; } = isMatched;

    /// <summary>
    /// Gets how the item was matched.
    /// </summary>
    public string MatchType { get; } = matchType;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
