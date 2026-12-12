// <copyright file="ShelfLifeBucketDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// The lots, quantity and value of one traffic-light class.
/// </summary>
/// <param name="Lots">The number of distinct lots.</param>
/// <param name="Quantity">The quantity on hand.</param>
/// <param name="Value">The value of the quantity on hand.</param>
public sealed record ShelfLifeBucketDto(int Lots, [property: FixedScaleDecimal(4)] decimal Quantity, [property: FixedScaleDecimal(4)] decimal Value);
