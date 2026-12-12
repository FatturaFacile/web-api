// <copyright file="CartonTypeGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.CartonTypes;

/// <summary>
/// The columns of the carton types grid.
/// </summary>
public static class CartonTypeGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<CartonType> Map { get; } = new GridColumnMap<CartonType>()
        .Add("id", c => c.Id)
        .Add("code", c => c.Code)
        .Add("name", c => c.Name)
        .Add("length_cm", c => c.LengthCm)
        .Add("width_cm", c => c.WidthCm)
        .Add("height_cm", c => c.HeightCm)
        .Add("tare_weight_kg", c => c.TareWeightKg)
        .Add("max_weight_kg", c => c.MaxWeightKg)
        .Add("unit_cost", c => c.UnitCost)
        .Add("is_active", c => c.IsActive)
        .Add("created_at", c => c.CreatedAt);
}
