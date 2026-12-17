// <copyright file="InspectionReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Domain.Manufacturing;

namespace FatturaFacile.Application.ShopControl.Quality;

/// <summary>Describes inspections with their measured values.</summary>
/// <param name="mapper">The mapper.</param>
public sealed class InspectionReader(IMapper mapper)
{
    /// <summary>Writes the measured values for storage.</summary>
    /// <param name="results">The values.</param>
    /// <returns>The stored text.</returns>
    public static string Write(IReadOnlyList<InspectionResultDto> results) => JsonSerializer.Serialize(results);

    /// <summary>Describes one inspection.</summary>
    /// <param name="inspection">The inspection.</param>
    /// <returns>The view.</returns>
    public ProductionInspectionDto Describe(ManufacturingQualityInspection inspection)
    {
        ArgumentNullException.ThrowIfNull(inspection);
        return mapper.Map<ProductionInspectionDto>(inspection) with
        {
            CharacteristicResults = string.IsNullOrEmpty(inspection.CharacteristicResults)
                ? []
                : JsonSerializer.Deserialize<List<InspectionResultDto>>(inspection.CharacteristicResults) ?? [],
        };
    }
}
