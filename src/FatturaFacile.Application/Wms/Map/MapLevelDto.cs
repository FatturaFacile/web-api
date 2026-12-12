// <copyright file="MapLevelDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Map;

/// <summary>
/// A level of a rack on the map, with its bins.
/// </summary>
/// <param name="Level">The level, the height of the bins (their Z coordinate).</param>
/// <param name="Bins">The bins.</param>
public sealed record MapLevelDto(int Level, IReadOnlyList<MapBinDto> Bins);
