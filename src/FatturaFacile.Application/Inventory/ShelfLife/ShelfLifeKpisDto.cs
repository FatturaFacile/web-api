// <copyright file="ShelfLifeKpisDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// The indicators of the shelf-life dashboard.
/// </summary>
/// <param name="Buckets">The lots, quantity and value of each traffic-light class.</param>
/// <param name="ExpiringSoonValue">The value of the red class.</param>
/// <param name="QuarantineValue">The value held in quarantine and scrap zones.</param>
/// <param name="TotalValue">The value of all classes.</param>
/// <param name="AsOf">The day the indicators are judged on.</param>
public sealed record ShelfLifeKpisDto(
    IReadOnlyDictionary<string, ShelfLifeBucketDto> Buckets,
    [property: FixedScaleDecimal(4)] decimal ExpiringSoonValue,
    [property: FixedScaleDecimal(4)] decimal QuarantineValue,
    [property: FixedScaleDecimal(4)] decimal TotalValue,
    string AsOf);
