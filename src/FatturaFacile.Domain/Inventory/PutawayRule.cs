// <copyright file="PutawayRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A putaway rule (table "putaway_rules"): tells where incoming stock of an item, of an item category or of any item should be stored
/// in a warehouse (a target bin, a target zone or a bin type), with the strategy that ranks the candidate bins.
/// </summary>
/// <param name="warehouseId">The warehouse the rule applies to.</param>
/// <param name="strategy">The strategy that ranks the candidate bins.</param>
public sealed class PutawayRule(Guid warehouseId, string strategy) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The strategy that stores the stock in the bin the rule names.
    /// </summary>
    public const string FixedLocation = "fixed_location";

    /// <summary>
    /// The strategy that prefers the bins that already hold the item.
    /// </summary>
    public const string Consolidate = "consolidate";

    /// <summary>
    /// The strategy that prefers the empty bins.
    /// </summary>
    public const string EmptyBin = "empty_bin";

    /// <summary>
    /// The priority of a rule that names none (lower goes first).
    /// </summary>
    public const int DefaultPriority = 100;

    /// <summary>
    /// The highest priority value a rule can take.
    /// </summary>
    public const int MaxPriority = 100000;

    /// <summary>
    /// The strategies a rule can name.
    /// </summary>
    public static readonly IReadOnlyList<string> Strategies = [FixedLocation, Consolidate, EmptyBin];

    /// <summary>
    /// The temperature controls a rule can name.
    /// </summary>
    public static readonly IReadOnlyList<string> TemperatureControls = ["ambient", "chilled", "frozen", "hazmat"];

    /// <summary>
    /// The packaging units a rule can name.
    /// </summary>
    public static readonly IReadOnlyList<string> PackagingUnits = ["pallet", "box", "unit"];

    /// <summary>
    /// The bin types that take putaway.
    /// </summary>
    public static readonly IReadOnlyList<string> BinTypes = ["storage", "picking", "bulk"];

    private PutawayRule()
        : this(Guid.Empty, FixedLocation)
    {
    }

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the warehouse the rule applies to.
    /// </summary>
    public Guid WarehouseId { get; private set; } = warehouseId;

    /// <summary>
    /// Gets the item the rule is limited to, if any.
    /// </summary>
    public Guid? StockItemId { get; private set; }

    /// <summary>
    /// Gets the item category the rule is limited to, if any.
    /// </summary>
    public Guid? CategoryId { get; private set; }

    /// <summary>
    /// Gets the zone the stock goes to, if any.
    /// </summary>
    public Guid? TargetZoneId { get; private set; }

    /// <summary>
    /// Gets the bin the stock goes to, if any.
    /// </summary>
    public Guid? TargetBinId { get; private set; }

    /// <summary>
    /// Gets the bin type the stock goes to, if any.
    /// </summary>
    public string? BinType { get; private set; }

    /// <summary>
    /// Gets the ABC class the rule is limited to, if any.
    /// </summary>
    public string? AbcClass { get; private set; }

    /// <summary>
    /// Gets the temperature control the rule is limited to, if any.
    /// </summary>
    public string? TemperatureControl { get; private set; }

    /// <summary>
    /// Gets the packaging unit the rule is limited to, if any.
    /// </summary>
    public string? PackagingUnit { get; private set; }

    /// <summary>
    /// Gets the strategy that ranks the candidate bins.
    /// </summary>
    public string Strategy { get; private set; } = strategy;

    /// <summary>
    /// Gets the priority (lower first).
    /// </summary>
    public int Priority { get; private set; } = DefaultPriority;

    /// <summary>
    /// Gets a value indicating whether the rule directs putaway.
    /// </summary>
    public bool IsActive { get; private set; } = true;

    /// <summary>
    /// Gets how specific the rule is: 0 for an item rule, 1 for a category rule and 2 for a rule of every item (lower is tried first).
    /// </summary>
    public int Specificity => (StockItemId, CategoryId) switch
    {
        (not null, _) => 0,
        (null, not null) => 1,
        _ => 2,
    };

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the warehouse, the strategy, the priority and the active flag.
    /// </summary>
    /// <param name="newWarehouseId">The warehouse.</param>
    /// <param name="newStrategy">The strategy.</param>
    /// <param name="priority">The priority.</param>
    /// <param name="isActive">Whether the rule directs putaway.</param>
    public void Revise(Guid newWarehouseId, string newStrategy, int priority, bool isActive)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(newStrategy);
        WarehouseId = newWarehouseId;
        Strategy = newStrategy;
        Priority = priority;
        IsActive = isActive;
    }

    /// <summary>
    /// Sets what the rule is limited to.
    /// </summary>
    /// <param name="stockItemId">The item.</param>
    /// <param name="categoryId">The item category.</param>
    /// <param name="abcClass">The ABC class.</param>
    /// <param name="temperatureControl">The temperature control.</param>
    /// <param name="packagingUnit">The packaging unit.</param>
    public void Scope(Guid? stockItemId, Guid? categoryId, string? abcClass, string? temperatureControl, string? packagingUnit)
    {
        StockItemId = stockItemId;
        CategoryId = categoryId;
        AbcClass = abcClass;
        TemperatureControl = temperatureControl;
        PackagingUnit = packagingUnit;
    }

    /// <summary>
    /// Sets where the stock goes.
    /// </summary>
    /// <param name="targetZoneId">The zone.</param>
    /// <param name="targetBinId">The bin.</param>
    /// <param name="binType">The bin type.</param>
    public void Target(Guid? targetZoneId, Guid? targetBinId, string? binType)
    {
        TargetZoneId = targetZoneId;
        TargetBinId = targetBinId;
        BinType = binType;
    }
}
