// <copyright file="MapAisleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Map;

/// <summary>
/// An aisle on the map, with its racks.
/// </summary>
/// <param name="Code">The code.</param>
/// <param name="Racks">The racks.</param>
public sealed record MapAisleDto(string Code, IReadOnlyList<MapRackDto> Racks);
