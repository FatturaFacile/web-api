// <copyright file="CensusApiaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The figures of one apiary in a census snapshot.
/// </summary>
/// <param name="ApiaryId">The apiary.</param>
/// <param name="Code">The apiary code.</param>
/// <param name="Name">The apiary name.</param>
/// <param name="RegistryCode">The registry code.</param>
/// <param name="Municipality">The municipality.</param>
/// <param name="ProvinceCanton">The province or canton.</param>
/// <param name="ApiaryType">The apiary type.</param>
/// <param name="Latitude">The latitude.</param>
/// <param name="Longitude">The longitude.</param>
/// <param name="Hives">The productive hives.</param>
/// <param name="Nuclei">The nuclei.</param>
public sealed record CensusApiaryDto(
    Guid ApiaryId,
    string Code,
    string Name,
    string? RegistryCode,
    string? Municipality,
    string? ProvinceCanton,
    string ApiaryType,
    decimal? Latitude,
    decimal? Longitude,
    int Hives,
    int Nuclei);
