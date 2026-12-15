// <copyright file="PickingWaveCriteriaFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>Merges the typed filters of a request with the values of a saved rule; the typed ones win.</summary>
public static class PickingWaveCriteriaFactory
{
    /// <summary>Creates the criteria.</summary>
    /// <param name="rule">The rule, if any; without one the warehouse filter is required.</param>
    /// <param name="query">The filters.</param>
    /// <returns>The criteria.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">No warehouse was named.</exception>
    public static PickingWaveCriteria Create(PickingWaveRule? rule, PreviewPickingWaveQuery query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new PickingWaveCriteria
        {
            WarehouseId = query.WarehouseId.Value ?? rule?.WarehouseId ?? throw WmsErrors.WarehouseNotFound(),
            CustomerId = query.CustomerId.Value,
            CarrierIds = query.CarrierIds.Value is { Count: > 0 } sent ? Ids(sent) : rule?.CarrierIds ?? [],
            DeliveryDateFrom = query.DeliveryDateFrom.Value is { } from ? DateOnly.FromDateTime(from) : null,
            DeliveryDateTo = query.DeliveryDateTo.Value is { } to ? DateOnly.FromDateTime(to) : null,
            CutoffTime = WmsRules.ParseTime(query.CutoffTime.Value) ?? rule?.CutoffTime,
            ProductCategoryId = query.ProductCategoryId.Value,
            SingleLineOnly = query.SingleLineOnly.Value ?? rule?.SingleLineOnly ?? false,
            ShippingZone = string.IsNullOrEmpty(query.ShippingZone.Value) ? rule?.ShippingZone : query.ShippingZone.Value,
            CountryCodes = query.CountryCodes.Value is { Count: > 0 } countries ? countries : rule?.CountryCodes ?? [],
            PostalCodePrefixes = query.PostalCodePrefixes.Value is { Count: > 0 } prefixes ? prefixes : rule?.PostalCodePrefixes ?? [],
            DeliveryPriority = query.DeliveryPriority.Value ?? rule?.DeliveryPriority ?? WmsDeliveryPriorities.All,
            MaxOrders = query.MaxOrders.Value ?? rule?.MaxOrdersPerWave,
            MaxLines = query.MaxLines.Value ?? rule?.MaxLinesPerWave,
            MaxWeightKg = query.MaxWeightKg.Value ?? rule?.MaxTotalWeightKg,
            SalesOrderIds = Ids(query.SalesOrderIds.Value),
        };
    }

    private static List<Guid> Ids(IReadOnlyList<string>? values) =>
        values is null ? [] : [.. values.Select(Guid.Parse)];
}
