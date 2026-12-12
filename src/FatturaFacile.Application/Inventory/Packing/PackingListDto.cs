// <copyright file="PackingListDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Inventory.Packing;

/// <summary>
/// A packing list with its packages (Laravel "StockPackingController::present").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="PackingNumber">The packing list number.</param>
/// <param name="StockPickListId">The pick list.</param>
/// <param name="DeliveryNoteId">The delivery note, if any.</param>
/// <param name="TotalPackages">The top-level packages.</param>
/// <param name="CartonsCount">The cartons.</param>
/// <param name="PalletsCount">The pallets.</param>
/// <param name="NetWeightKg">The net weight in kilograms.</param>
/// <param name="GrossWeightKg">The gross weight in kilograms.</param>
/// <param name="TotalVolumeM3">The volume in cubic metres.</param>
/// <param name="PackedAt">When it was packed.</param>
/// <param name="Packages">The packages.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel resource field by field.")]
public sealed record PackingListDto(
    Guid Id,
    string PackingNumber,
    Guid StockPickListId,
    Guid? DeliveryNoteId,
    int TotalPackages,
    int CartonsCount,
    int PalletsCount,
    decimal NetWeightKg,
    decimal GrossWeightKg,
    decimal TotalVolumeM3,
    DateTime PackedAt,
    IReadOnlyList<PackageDto> Packages);
