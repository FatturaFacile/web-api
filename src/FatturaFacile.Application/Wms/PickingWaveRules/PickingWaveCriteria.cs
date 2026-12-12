// <copyright file="PickingWaveCriteria.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// What selects the sales orders of a wave: filters and size caps, taken from a saved rule and the filters sent with the request
/// (Laravel "WaveCriteria").
/// </summary>
public sealed record PickingWaveCriteria
{
    /// <summary>Gets the warehouse the wave picks from.</summary>
    public required Guid WarehouseId { get; init; }

    /// <summary>Gets the customer to keep.</summary>
    public Guid? CustomerId { get; init; }

    /// <summary>Gets the carriers to keep (all when empty).</summary>
    public IReadOnlyList<Guid> CarrierIds { get; init; } = [];

    /// <summary>Gets the earliest delivery date.</summary>
    public DateOnly? DeliveryDateFrom { get; init; }

    /// <summary>Gets the latest delivery date.</summary>
    public DateOnly? DeliveryDateTo { get; init; }

    /// <summary>Gets the cut-off time: orders confirmed after it today are left out.</summary>
    public TimeOnly? CutoffTime { get; init; }

    /// <summary>Gets the stock item category to keep.</summary>
    public Guid? ProductCategoryId { get; init; }

    /// <summary>Gets a value indicating whether only single-line orders are kept.</summary>
    public bool SingleLineOnly { get; init; }

    /// <summary>Gets the shipping zone to keep.</summary>
    public string? ShippingZone { get; init; }

    /// <summary>Gets the destination countries to keep.</summary>
    public IReadOnlyList<string> CountryCodes { get; init; } = [];

    /// <summary>Gets the destination postal code prefixes to keep.</summary>
    public IReadOnlyList<string> PostalCodePrefixes { get; init; } = [];

    /// <summary>Gets the delivery priority to keep ("all" keeps every one).</summary>
    public string DeliveryPriority { get; init; } = "all";

    /// <summary>Gets the most orders of the wave.</summary>
    public int? MaxOrders { get; init; }

    /// <summary>Gets the most lines of the wave.</summary>
    public int? MaxLines { get; init; }

    /// <summary>Gets the heaviest wave, in kilograms.</summary>
    public decimal? MaxWeightKg { get; init; }

    /// <summary>Gets an explicit selection of orders; when given, only these are considered.</summary>
    public IReadOnlyList<Guid> SalesOrderIds { get; init; } = [];
}
