// <copyright file="PackedPackage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Packing;

/// <summary>
/// A validated package of a mixed packing.
/// </summary>
/// <param name="PackageType">The type: box, carton or pallet.</param>
/// <param name="TareWeightKg">The empty weight in kilograms.</param>
/// <param name="Contents">What the package holds.</param>
public sealed record PackedPackage(string PackageType, decimal TareWeightKg, IReadOnlyList<PackedPackageItem> Contents);
