// <copyright file="CarrierServiceGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.CarrierServices;

/// <summary>
/// The columns of the carrier services grid.
/// </summary>
public static class CarrierServiceGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<CarrierService> Map { get; } = new GridColumnMap<CarrierService>()
        .Add("id", s => s.Id)
        .Add("shipping_carrier_id", s => s.ShippingCarrierId)
        .Add("code", s => s.Code)
        .Add("name", s => s.Name)
        .Add("volumetric_divisor", s => s.VolumetricDivisor)
        .Add("max_weight_kg", s => s.MaxWeightKg)
        .Add("transit_days", s => s.TransitDays)
        .Add("currency", s => s.Currency)
        .Add("is_active", s => s.IsActive)
        .Add("created_at", s => s.CreatedAt);
}
