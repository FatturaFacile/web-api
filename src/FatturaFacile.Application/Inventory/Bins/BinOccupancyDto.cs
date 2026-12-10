// <copyright file="BinOccupancyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Bins;

/// <summary>
/// What a bin holds at the moment.
/// </summary>
/// <param name="Quantity">The quantity on hand, four decimals.</param>
/// <param name="WeightKg">The weight in kilograms, three decimals.</param>
/// <param name="VolumeM3">The volume in cubic metres, five decimals.</param>
/// <param name="Items">The number of distinct stock items.</param>
public sealed record BinOccupancyDto(string Quantity, string WeightKg, string VolumeM3, int Items);
