// <copyright file="InventoryCountPolicy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// The counting policy of a tenant (table "inventory_count_policies"). Only the ABC settings are mapped so far, the counting
/// slices add the cadences, the recount and approval rules and the ledger accounts. A tenant without a row uses the defaults.
/// </summary>
public sealed class InventoryCountPolicy : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The default share of class A (percent).
    /// </summary>
    public const decimal DefaultAShare = 80m;

    /// <summary>
    /// The default share of classes A and B (percent).
    /// </summary>
    public const decimal DefaultBShare = 95m;

    /// <summary>
    /// The default length of the ABC consumption period in days.
    /// </summary>
    public const int DefaultPeriodDays = 365;

    /// <summary>
    /// The default class of a new item.
    /// </summary>
    public const string DefaultNewItemClass = "C";

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the share of class A (percent).
    /// </summary>
    public decimal AbcAShare { get; private set; } = DefaultAShare;

    /// <summary>
    /// Gets the share of classes A and B (percent).
    /// </summary>
    public decimal AbcBShare { get; private set; } = DefaultBShare;

    /// <summary>
    /// Gets the length of the ABC consumption period in days.
    /// </summary>
    public int AbcPeriodDays { get; private set; } = DefaultPeriodDays;

    /// <summary>
    /// Gets the class given to a new item.
    /// </summary>
    public string NewItemClass { get; private set; } = DefaultNewItemClass;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the ABC settings.
    /// </summary>
    /// <param name="aShare">The share of class A.</param>
    /// <param name="bShare">The share of classes A and B.</param>
    /// <param name="periodDays">The length of the consumption period.</param>
    /// <param name="newItemClass">The class of a new item.</param>
    public void SetAbc(decimal aShare, decimal bShare, int periodDays, string newItemClass)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newItemClass);
        AbcAShare = aShare;
        AbcBShare = bShare;
        AbcPeriodDays = periodDays;
        NewItemClass = newItemClass;
    }
}
