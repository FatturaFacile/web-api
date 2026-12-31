// <copyright file="AreaOccupancyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.AccessAdmin;

/// <summary>How many people are in an area.</summary>
/// <param name="Occupancy">The people inside.</param>
/// <param name="Capacity">The capacity.</param>
public sealed record AreaOccupancyDto(
    [property: JsonPropertyName("occupancy")] int Occupancy,
    [property: JsonPropertyName("capacity")] int? Capacity);
