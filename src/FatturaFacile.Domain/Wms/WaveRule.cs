// <copyright file="WaveRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// A rule that groups the open pick tasks of a warehouse into a wave, table "wms_wave_rules" (Laravel "WmsWaveRule").
/// </summary>
public sealed class WaveRule : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest name.</summary>
    public const int NameMaxLength = 120;

    /// <summary>The longest reference prefix.</summary>
    public const int ReferencePrefixMaxLength = 60;

    /// <summary>The longest notes.</summary>
    public const int NotesMaxLength = 5000;

    /// <summary>The highest minimum priority.</summary>
    public const int MaxMinPriority = 100;

    /// <summary>The longest due window, in hours.</summary>
    public const int MaxDueWithinHours = 720;

    /// <summary>The highest number of tasks of a wave.</summary>
    public const int TaskLimit = 1000;

    /// <summary>The highest rule priority.</summary>
    public const int MaxPriority = 1000;

    /// <summary>The minimum number of tasks of a wave when not sent.</summary>
    public const int DefaultMinTasks = 1;

    /// <summary>The maximum number of tasks of a wave when not sent.</summary>
    public const int DefaultMaxTasks = 50;

    /// <summary>The rule priority when not sent.</summary>
    public const int DefaultPriority = 100;

    /// <summary>
    /// Initializes a new instance of the <see cref="WaveRule"/> class.
    /// </summary>
    /// <param name="warehouseId">The warehouse the rule belongs to.</param>
    /// <param name="name">The name.</param>
    /// <param name="criteria">The selection criteria.</param>
    /// <param name="sizing">The size bounds and the priority.</param>
    /// <param name="isActive">Whether the rule is used.</param>
    /// <param name="notes">The notes.</param>
    public WaveRule(Guid warehouseId, string name, WaveRuleCriteria criteria, WaveRuleSizing sizing, bool isActive, string? notes)
    {
        WarehouseId = warehouseId;
        Name = string.Empty;
        Change(name, criteria, sizing, isActive, notes);
    }

    /// <summary>Initializes a new instance of the <see cref="WaveRule"/> class for the persistence layer.</summary>
    private WaveRule()
    {
        Name = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the warehouse.</summary>
    public Guid WarehouseId { get; }

    /// <summary>Gets the name.</summary>
    public string Name { get; private set; }

    /// <summary>Gets the lowest task priority the rule picks up.</summary>
    public int? MinPriority { get; private set; }

    /// <summary>Gets the due window of the tasks, in hours.</summary>
    public int? DueWithinHours { get; private set; }

    /// <summary>Gets the prefix of the task references the rule picks up.</summary>
    public string? ReferencePrefix { get; private set; }

    /// <summary>Gets the fewest tasks a wave needs.</summary>
    public int MinTasks { get; private set; }

    /// <summary>Gets the most tasks a wave takes.</summary>
    public int MaxTasks { get; private set; }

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
    /// <param name="criteria">The selection criteria.</param>
    /// <param name="sizing">The size bounds and the priority.</param>
    /// <param name="isActive">Whether the rule is used.</param>
    /// <param name="notes">The notes.</param>
    /// <exception cref="ArgumentOutOfRangeException">The minimum number of tasks exceeds the maximum.</exception>
    public void Change(string name, WaveRuleCriteria criteria, WaveRuleSizing sizing, bool isActive, string? notes)
    {
        ArgumentNullException.ThrowIfNull(criteria);
        ArgumentNullException.ThrowIfNull(sizing);
        Name = CatalogText.Required(name, NameMaxLength, nameof(name));
        MinPriority = criteria.MinPriority;
        DueWithinHours = criteria.DueWithinHours;
        ReferencePrefix = CatalogText.Optional(criteria.ReferencePrefix, ReferencePrefixMaxLength, nameof(criteria));
        MinTasks = sizing.MinTasks;
        MaxTasks = sizing.MaxTasks >= sizing.MinTasks ? sizing.MaxTasks : throw new ArgumentOutOfRangeException(nameof(sizing), sizing.MaxTasks, "The minimum number of tasks exceeds the maximum.");
        Priority = sizing.Priority;
        IsActive = isActive;
        Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
    }
}
