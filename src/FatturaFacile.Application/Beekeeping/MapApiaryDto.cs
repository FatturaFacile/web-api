// <copyright file="MapApiaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// An apiary pin of the map.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Country">The country.</param>
/// <param name="ApiaryType">The apiary type.</param>
/// <param name="Latitude">The latitude.</param>
/// <param name="Longitude">The longitude.</param>
/// <param name="ForagingRadiusM">The foraging radius in metres.</param>
/// <param name="HiveCount">The live hives.</param>
/// <param name="LockedHives">The hives in withdrawal today.</param>
/// <param name="OverlapCount">The overlapping foraging circles.</param>
public sealed record MapApiaryDto(
    Guid Id,
    string Code,
    string Name,
    string Country,
    string ApiaryType,
    decimal? Latitude,
    decimal? Longitude,
    int ForagingRadiusM,
    int HiveCount,
    int LockedHives,
    int OverlapCount);
