// <copyright file="PackageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Packing;

/// <summary>
/// A package of a packing list.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="PackageNumber">The package number.</param>
/// <param name="PackageType">The type: box, carton or pallet.</param>
/// <param name="ParentPackageId">The pallet that carries the package, if any.</param>
/// <param name="NetWeightKg">The weight of the contents in kilograms.</param>
/// <param name="TareWeightKg">The empty weight in kilograms.</param>
/// <param name="GrossWeightKg">The weight with the package in kilograms.</param>
/// <param name="Items">What the package holds.</param>
public sealed record PackageDto(
    Guid Id,
    string PackageNumber,
    string PackageType,
    Guid? ParentPackageId,
    decimal NetWeightKg,
    decimal TareWeightKg,
    decimal GrossWeightKg,
    IReadOnlyList<PackageItemDto> Items);
