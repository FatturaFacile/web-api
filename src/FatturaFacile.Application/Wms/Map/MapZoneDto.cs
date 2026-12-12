// <copyright file="MapZoneDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Map;

/// <summary>
/// A zone on the map, with its aisles.
/// </summary>
/// <param name="Id">The zone.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="ZoneType">The zone type.</param>
/// <param name="TemperatureControl">The temperature class of the zone ("ambient" while zones carry none).</param>
/// <param name="Aisles">The aisles.</param>
public sealed record MapZoneDto(Guid Id, string Code, string Name, string ZoneType, string TemperatureControl, IReadOnlyList<MapAisleDto> Aisles);
