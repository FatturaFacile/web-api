// <copyright file="SaveGeoPriceListCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.MultiBranch;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Creates a geographic price list, or changes one; a field that is not sent keeps its value.</summary>
public sealed record SaveGeoPriceListCommand : ICommand<GeoPriceListDto>, ITransactionalRequest
{
    /// <summary>Gets the list to change; empty to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> CurrencyCode { get; init; }

    /// <summary>Gets the base price list.</summary>
    public Optional<Guid?> BasePriceListId { get; init; }

    /// <summary>Gets the zones.</summary>
    public Optional<GeoZones?> Zones { get; init; }

    /// <summary>Gets the markup or discount percentage.</summary>
    public Optional<decimal?> RegionalMarkupOrDiscountPct { get; init; }

    /// <summary>Gets the surcharge type.</summary>
    public Optional<string?> TransportZoneSurchargeType { get; init; }

    /// <summary>Gets the surcharge value.</summary>
    public Optional<decimal?> TransportZoneSurchargeValue { get; init; }

    /// <summary>Gets the weight tiers.</summary>
    public Optional<IReadOnlyList<GeoWeightTierInput>?> TransportZoneWeightTiers { get; init; }

    /// <summary>Gets the priority.</summary>
    public Optional<int?> Priority { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public Optional<DateOnly?> ValidTo { get; init; }

    /// <summary>Gets whether the list is used.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets the item prices that replace the current ones.</summary>
    public Optional<IReadOnlyList<GeoPriceOverrideInput>?> Overrides { get; init; }
}
