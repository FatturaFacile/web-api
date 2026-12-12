// <copyright file="PreviewPickingWaveQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// Simulates the wave a picking wave rule would plan ("POST /api/v1/wms/picking/wave-rules/{id}/preview"). The filters sent here win
/// over the values of the rule; nothing is saved and no stock is held.
/// </summary>
/// <param name="RuleId">The rule.</param>
public sealed record PreviewPickingWaveQuery(Guid RuleId) : IQuery<PickingWavePreviewDto>
{
    /// <summary>Gets the warehouse, when it differs from the one of the rule.</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>Gets the picking strategy.</summary>
    public Optional<string?> Strategy { get; init; }

    /// <summary>Gets the customer to keep.</summary>
    public Optional<Guid?> CustomerId { get; init; }

    /// <summary>Gets the carriers to keep, as sent.</summary>
    public Optional<IReadOnlyList<string>?> CarrierIds { get; init; }

    /// <summary>Gets the earliest delivery date.</summary>
    public Optional<DateTime?> DeliveryDateFrom { get; init; }

    /// <summary>Gets the latest delivery date.</summary>
    public Optional<DateTime?> DeliveryDateTo { get; init; }

    /// <summary>Gets the cut-off time ("H:i").</summary>
    public Optional<string?> CutoffTime { get; init; }

    /// <summary>Gets the stock item category to keep.</summary>
    public Optional<Guid?> ProductCategoryId { get; init; }

    /// <summary>Gets whether only single-line orders are kept.</summary>
    public Optional<bool?> SingleLineOnly { get; init; }

    /// <summary>Gets the shipping zone.</summary>
    public Optional<string?> ShippingZone { get; init; }

    /// <summary>Gets the destination countries.</summary>
    public Optional<IReadOnlyList<string>?> CountryCodes { get; init; }

    /// <summary>Gets the destination postal code prefixes.</summary>
    public Optional<IReadOnlyList<string>?> PostalCodePrefixes { get; init; }

    /// <summary>Gets the delivery priority.</summary>
    public Optional<string?> DeliveryPriority { get; init; }

    /// <summary>Gets the most orders of the wave.</summary>
    public Optional<int?> MaxOrders { get; init; }

    /// <summary>Gets the most lines of the wave.</summary>
    public Optional<int?> MaxLines { get; init; }

    /// <summary>Gets the heaviest wave, in kilograms.</summary>
    public Optional<decimal?> MaxWeightKg { get; init; }

    /// <summary>Gets an explicit selection of orders, as sent.</summary>
    public Optional<IReadOnlyList<string>?> SalesOrderIds { get; init; }

    /// <summary>Gets the cart a cluster wave would use.</summary>
    public Optional<Guid?> CartId { get; init; }
}
