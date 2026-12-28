// <copyright file="ApiaryMapDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The data of the map.
/// </summary>
/// <param name="Apiaries">The active apiaries.</param>
/// <param name="Overlaps">The overlapping foraging circles.</param>
public sealed record ApiaryMapDto(IReadOnlyList<MapApiaryDto> Apiaries, IReadOnlyList<ForagingOverlapDto> Overlaps);
