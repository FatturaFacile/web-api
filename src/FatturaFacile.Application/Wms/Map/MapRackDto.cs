// <copyright file="MapRackDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Map;

/// <summary>
/// A rack on the map, with its levels from the top down.
/// </summary>
/// <param name="Code">The code.</param>
/// <param name="Levels">The levels.</param>
public sealed record MapRackDto(string Code, IReadOnlyList<MapLevelDto> Levels);
