// <copyright file="PackingPackageInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Packing;

/// <summary>
/// One package of a mixed packing described by the request.
/// </summary>
/// <param name="PackageType">The type: box, carton or pallet.</param>
/// <param name="TareWeightKg">The empty weight in kilograms (zero when not stated).</param>
/// <param name="Items">What the package holds.</param>
public sealed record PackingPackageInput(Optional<string?> PackageType, Optional<decimal?> TareWeightKg, Optional<IReadOnlyList<PackingPackageItemInput>?> Items);
