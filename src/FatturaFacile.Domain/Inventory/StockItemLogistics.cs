// <copyright file="StockItemLogistics.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// The packaging and shelf-life master data of a stock item.
/// </summary>
/// <param name="ShelfLifeDays">The shelf life in days.</param>
/// <param name="DefaultMinResidualPercent">The residual shelf life share a lot must have.</param>
/// <param name="AlertLeadDays">The days before the expiry on which the alerts start.</param>
/// <param name="NetWeightKg">The net weight of one unit.</param>
/// <param name="UnitsPerCarton">The units in a carton.</param>
/// <param name="CartonsPerPallet">The cartons on a pallet.</param>
/// <param name="CartonTareKg">The tare weight of a carton.</param>
/// <param name="PalletTareKg">The tare weight of a pallet.</param>
public sealed record StockItemLogistics(
    int? ShelfLifeDays,
    decimal? DefaultMinResidualPercent,
    int? AlertLeadDays,
    decimal? NetWeightKg,
    int? UnitsPerCarton,
    int? CartonsPerPallet,
    decimal? CartonTareKg,
    decimal? PalletTareKg);
