// <copyright file="SlottingRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// A rule that tells which bins fast and slow moving items belong in, table "wms_slotting_rules" (Laravel "WmsSlottingRule").
/// </summary>
public sealed class SlottingRule : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest name.</summary>
    public const int NameMaxLength = 120;

    /// <summary>The longest notes.</summary>
    public const int NotesMaxLength = 5000;

    /// <summary>The highest velocity.</summary>
    public const decimal VelocityLimit = 9_999_999_999m;

    /// <summary>The highest rule priority.</summary>
    public const int MaxPriority = 1000;

    /// <summary>The rule priority when not sent.</summary>
    public const int DefaultPriority = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="SlottingRule"/> class.
    /// </summary>
    /// <param name="warehouseId">The warehouse the rule belongs to.</param>
    /// <param name="name">The name.</param>
    /// <param name="selection">The items the rule applies to.</param>
    /// <param name="target">Where the rule sends them.</param>
    /// <param name="isActive">Whether the rule is used.</param>
    /// <param name="notes">The notes.</param>
    public SlottingRule(Guid warehouseId, string name, SlottingRuleSelection selection, SlottingRuleTarget target, bool isActive, string? notes)
    {
        WarehouseId = warehouseId;
        Name = string.Empty;
        TargetBinType = string.Empty;
        Change(name, selection, target, isActive, notes);
    }

    /// <summary>Initializes a new instance of the <see cref="SlottingRule"/> class for the persistence layer.</summary>
    private SlottingRule()
    {
        Name = string.Empty;
        TargetBinType = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the warehouse.</summary>
    public Guid WarehouseId { get; }

    /// <summary>Gets the name.</summary>
    public string Name { get; private set; }

    /// <summary>Gets the ABC class the rule applies to.</summary>
    public string? AbcClass { get; private set; }

    /// <summary>Gets the lowest velocity the rule applies to.</summary>
    public decimal? MinVelocity { get; private set; }

    /// <summary>Gets the highest velocity the rule applies to.</summary>
    public decimal? MaxVelocity { get; private set; }

    /// <summary>Gets the bin type the rule sends items to.</summary>
    public string TargetBinType { get; private set; }

    /// <summary>Gets the zone the rule sends items to.</summary>
    public Guid? TargetZoneId { get; private set; }

    /// <summary>Gets the priority of the rule.</summary>
    public int Priority { get; private set; }

    /// <summary>Gets a value indicating whether the rule is used.</summary>
    public bool IsActive { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Changes the rule.</summary>
    /// <param name="name">The name.</param>
    /// <param name="selection">The items the rule applies to.</param>
    /// <param name="target">Where the rule sends them.</param>
    /// <param name="isActive">Whether the rule is used.</param>
    /// <param name="notes">The notes.</param>
    /// <exception cref="ArgumentOutOfRangeException">The class or the bin type is unknown, or the minimum velocity exceeds the maximum.</exception>
    public void Change(string name, SlottingRuleSelection selection, SlottingRuleTarget target, bool isActive, string? notes)
    {
        ArgumentNullException.ThrowIfNull(selection);
        ArgumentNullException.ThrowIfNull(target);
        Name = CatalogText.Required(name, NameMaxLength, nameof(name));
        AbcClass = selection.AbcClass is null || WmsAbcClasses.All.Contains(selection.AbcClass, StringComparer.Ordinal)
            ? selection.AbcClass
            : throw new ArgumentOutOfRangeException(nameof(selection), selection.AbcClass, "Unknown ABC class.");
        MinVelocity = selection.MinVelocity;
        MaxVelocity = selection.MinVelocity is { } low && selection.MaxVelocity is { } high && low > high
            ? throw new ArgumentOutOfRangeException(nameof(selection), low, "The minimum velocity exceeds the maximum.")
            : selection.MaxVelocity;
        TargetBinType = WmsSlottingBinTypes.All.Contains(target.BinType, StringComparer.Ordinal)
            ? target.BinType
            : throw new ArgumentOutOfRangeException(nameof(target), target.BinType, "Unknown target bin type.");
        TargetZoneId = target.ZoneId;
        Priority = target.Priority;
        IsActive = isActive;
        Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
    }
}
