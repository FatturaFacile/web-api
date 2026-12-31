// <copyright file="GeoPriceListDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MultiBranch;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>A geographic price list.</summary>
public sealed record GeoPriceListDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string CurrencyCode { get; init; } = string.Empty;

    /// <summary>Gets the base price list.</summary>
    public Guid? BasePriceListId { get; init; }

    /// <summary>Gets the zones.</summary>
    public GeoZones RegionCantonOrBranchList { get; init; } = GeoZones.Everywhere;

    /// <summary>Gets the markup or discount percentage.</summary>
    public decimal RegionalMarkupOrDiscountPct { get; init; }

    /// <summary>Gets the surcharge type.</summary>
    public string TransportZoneSurchargeType { get; init; } = string.Empty;

    /// <summary>Gets the surcharge value.</summary>
    public decimal TransportZoneSurchargeValue { get; init; }

    /// <summary>Gets the weight tiers.</summary>
    public IReadOnlyList<GeoWeightTier> TransportZoneWeightTiers { get; init; } = [];

    /// <summary>Gets the priority.</summary>
    public int Priority { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public DateOnly? ValidFrom { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public DateOnly? ValidTo { get; init; }

    /// <summary>Gets a value indicating whether the list is used.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the number of item prices.</summary>
    public int? OverridesCount { get; init; }

    /// <summary>Gets the item prices; <see langword="null"/> in the list of the price lists.</summary>
    public IReadOnlyList<GeoPriceOverrideDto>? Overrides { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }
}
