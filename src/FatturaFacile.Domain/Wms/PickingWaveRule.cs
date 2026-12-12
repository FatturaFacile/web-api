// <copyright file="PickingWaveRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// A saved preset that selects and groups the open sales orders of a warehouse into picking waves, table "picking_wave_rules" (Laravel
/// "PickingWaveRule"): carriers, cut-off, delivery priority, destination, single-line orders, wave size caps and the picking strategy.
/// </summary>
public sealed class PickingWaveRule : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>The longest name.</summary>
    public const int NameMaxLength = 120;

    /// <summary>The longest code.</summary>
    public const int CodeMaxLength = 40;

    /// <summary>The longest shipping zone.</summary>
    public const int ShippingZoneMaxLength = 60;

    /// <summary>The longest postal code prefix.</summary>
    public const int PostalPrefixMaxLength = 10;

    /// <summary>The longest notes.</summary>
    public const int NotesMaxLength = 5000;

    /// <summary>The highest priority.</summary>
    public const int MaxPriority = 1000;

    /// <summary>The priority when not sent.</summary>
    public const int DefaultPriority = 100;

    /// <summary>The most carriers of a rule.</summary>
    public const int MaxCarriers = 50;

    /// <summary>The most country codes of a rule.</summary>
    public const int MaxCountryCodes = 60;

    /// <summary>The most postal code prefixes of a rule.</summary>
    public const int MaxPostalPrefixes = 100;

    /// <summary>The most orders a wave can be capped to.</summary>
    public const int MaxOrdersLimit = 5000;

    /// <summary>The most lines a wave can be capped to.</summary>
    public const int MaxLinesLimit = 50_000;

    /// <summary>The lowest weight cap.</summary>
    public const decimal MinWeightLimit = 0.001m;

    /// <summary>The highest weight cap.</summary>
    public const decimal MaxWeightLimit = 999_999_999m;

    /// <summary>
    /// Initializes a new instance of the <see cref="PickingWaveRule"/> class.
    /// </summary>
    /// <param name="warehouseId">The warehouse the rule belongs to.</param>
    /// <param name="terms">The values of the rule.</param>
    public PickingWaveRule(Guid warehouseId, PickingWaveRuleTerms terms)
    {
        WarehouseId = warehouseId;
        Name = string.Empty;
        Code = string.Empty;
        DeliveryPriority = WmsDeliveryPriorities.All;
        DefaultPickingStrategy = WmsPickingStrategies.Wave;
        CarrierIds = [];
        CountryCodes = [];
        PostalCodePrefixes = [];
        Change(terms);
    }

    /// <summary>Initializes a new instance of the <see cref="PickingWaveRule"/> class for the persistence layer.</summary>
    private PickingWaveRule()
    {
        Name = string.Empty;
        Code = string.Empty;
        DeliveryPriority = WmsDeliveryPriorities.All;
        DefaultPickingStrategy = WmsPickingStrategies.Wave;
        CarrierIds = [];
        CountryCodes = [];
        PostalCodePrefixes = [];
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets the warehouse.</summary>
    public Guid WarehouseId { get; }

    /// <summary>Gets the name.</summary>
    public string Name { get; private set; }

    /// <summary>Gets the code.</summary>
    public string Code { get; private set; }

    /// <summary>Gets a value indicating whether the rule can be used.</summary>
    public bool IsActive { get; private set; }

    /// <summary>Gets the priority (lowest first).</summary>
    public int Priority { get; private set; }

    /// <summary>Gets the carriers the rule picks orders of (all when empty).</summary>
    public IReadOnlyList<Guid> CarrierIds { get; private set; }

    /// <summary>Gets the cut-off time of the day.</summary>
    public TimeOnly? CutoffTime { get; private set; }

    /// <summary>Gets the delivery priority.</summary>
    public string DeliveryPriority { get; private set; }

    /// <summary>Gets the shipping zone.</summary>
    public string? ShippingZone { get; private set; }

    /// <summary>Gets the destination countries.</summary>
    public IReadOnlyList<string> CountryCodes { get; private set; }

    /// <summary>Gets the destination postal code prefixes.</summary>
    public IReadOnlyList<string> PostalCodePrefixes { get; private set; }

    /// <summary>Gets a value indicating whether only single-line orders are picked.</summary>
    public bool SingleLineOnly { get; private set; }

    /// <summary>Gets the most orders of a wave.</summary>
    public int? MaxOrdersPerWave { get; private set; }

    /// <summary>Gets the most lines of a wave.</summary>
    public int? MaxLinesPerWave { get; private set; }

    /// <summary>Gets the heaviest wave, in kilograms.</summary>
    public decimal? MaxTotalWeightKg { get; private set; }

    /// <summary>Gets the picking strategy.</summary>
    public string DefaultPickingStrategy { get; private set; }

    /// <summary>Gets a value indicating whether a wave of the rule is released at once.</summary>
    public bool AutoRelease { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>Changes the rule.</summary>
    /// <param name="terms">The values of the rule.</param>
    /// <exception cref="ArgumentOutOfRangeException">The delivery priority or the strategy is unknown.</exception>
    public void Change(PickingWaveRuleTerms terms)
    {
        ArgumentNullException.ThrowIfNull(terms);
        Name = CatalogText.Required(terms.Name, NameMaxLength, nameof(terms));
        Code = CatalogText.Required(terms.Code, CodeMaxLength, nameof(terms));
        IsActive = terms.IsActive;
        Priority = terms.Priority;
        CarrierIds = [.. terms.CarrierIds.Distinct()];
        CutoffTime = terms.CutoffTime;
        DeliveryPriority = WmsDeliveryPriorities.Values.Contains(terms.DeliveryPriority, StringComparer.Ordinal)
            ? terms.DeliveryPriority
            : throw new ArgumentOutOfRangeException(nameof(terms), terms.DeliveryPriority, "Unknown delivery priority.");
        ShippingZone = CatalogText.Optional(terms.ShippingZone, ShippingZoneMaxLength, nameof(terms));
        CountryCodes = [.. terms.CountryCodes];
        PostalCodePrefixes = [.. terms.PostalCodePrefixes];
        SingleLineOnly = terms.SingleLineOnly;
        MaxOrdersPerWave = terms.MaxOrdersPerWave;
        MaxLinesPerWave = terms.MaxLinesPerWave;
        MaxTotalWeightKg = terms.MaxTotalWeightKg is { } weight ? Math.Round(weight, 3, MidpointRounding.AwayFromZero) : null;
        DefaultPickingStrategy = WmsPickingStrategies.Values.Contains(terms.DefaultPickingStrategy, StringComparer.Ordinal)
            ? terms.DefaultPickingStrategy
            : throw new ArgumentOutOfRangeException(nameof(terms), terms.DefaultPickingStrategy, "Unknown picking strategy.");
        AutoRelease = terms.AutoRelease;
        Notes = CatalogText.Optional(terms.Notes, NotesMaxLength, nameof(terms));
    }
}
