// <copyright file="GeographicRegionalPriceList.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.MultiBranch;

/// <summary>A price list of a canton, region or branch (table "geographic_regional_price_lists").</summary>
public sealed class GeographicRegionalPriceList : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique per tenant.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the ISO 4217 currency.</summary>
    public string CurrencyCode { get; set; } = "CHF";

    /// <summary>Gets or sets the price list the base prices come from; without one, the product sale price.</summary>
    public Guid? BasePriceListId { get; set; }

    /// <summary>Gets or sets the zones.</summary>
    public GeoZones Zones { get; set; } = GeoZones.Everywhere;

    /// <summary>Gets or sets the signed percentage applied to the base price.</summary>
    public decimal RegionalMarkupOrDiscountPct { get; set; }

    /// <summary>Gets or sets the surcharge type, one of <see cref="GeoSurchargeTypes"/>.</summary>
    public string TransportZoneSurchargeType { get; set; } = GeoSurchargeTypes.Fixed;

    /// <summary>Gets or sets the fixed amount or percentage of the surcharge.</summary>
    public decimal TransportZoneSurchargeValue { get; set; }

    /// <summary>Gets or sets the weight tiers of the surcharge.</summary>
    public IReadOnlyList<GeoWeightTier>? TransportZoneWeightTiers { get; set; }

    /// <summary>Gets or sets the priority; the lowest wins.</summary>
    public int Priority { get; set; } = 100;

    /// <summary>Gets or sets the first day of validity.</summary>
    public DateOnly? ValidFrom { get; set; }

    /// <summary>Gets or sets the last day of validity.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <summary>Gets or sets a value indicating whether the list is used.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
