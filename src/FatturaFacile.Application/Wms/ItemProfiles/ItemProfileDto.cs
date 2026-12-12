// <copyright file="ItemProfileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.ItemProfiles;

/// <summary>
/// A stock item with its logistic profile (Laravel "ItemLogisticsProfileResource").
/// </summary>
/// <param name="StockItemId">The stock item.</param>
/// <param name="Sku">The SKU of the item.</param>
/// <param name="Name">The name of the item.</param>
/// <param name="WeightKg">The weight of the item in kilograms.</param>
/// <param name="VolumeM3">The volume of the item in cubic metres.</param>
/// <param name="LengthCm">The packed length in centimetres.</param>
/// <param name="WidthCm">The packed width in centimetres.</param>
/// <param name="HeightCm">The packed height in centimetres.</param>
/// <param name="IsStackable">Whether the item can be stacked; true while there is no profile.</param>
/// <param name="HasDimensions">Whether the three dimensions are known.</param>
/// <param name="HasProfile">Whether a profile was saved for the item.</param>
public sealed record ItemProfileDto(Guid StockItemId, string Sku, string Name, decimal? WeightKg, decimal? VolumeM3, decimal? LengthCm, decimal? WidthCm, decimal? HeightCm, bool IsStackable, bool HasDimensions, bool HasProfile);
