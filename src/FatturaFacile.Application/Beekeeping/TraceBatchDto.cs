// <copyright file="TraceBatchDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// An extraction batch in a trace, with its supers and jar lots.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="LotCode">The lot code.</param>
/// <param name="ExtractedOn">The extraction date.</param>
/// <param name="BotanicalOrigin">The botanical origin.</param>
/// <param name="ExtractedKg">The extracted honey.</param>
/// <param name="TankCode">The maturation tank.</param>
/// <param name="MoisturePct">The moisture.</param>
/// <param name="HmfMgKg">The HMF.</param>
/// <param name="QualityWarnings">The warning codes.</param>
/// <param name="Intakes">The supers.</param>
/// <param name="JarLots">The jar lots.</param>
public sealed record TraceBatchDto(
    Guid Id,
    string LotCode,
    DateOnly ExtractedOn,
    string BotanicalOrigin,
    decimal ExtractedKg,
    string? TankCode,
    decimal? MoisturePct,
    decimal? HmfMgKg,
    IReadOnlyList<string> QualityWarnings,
    IReadOnlyList<TraceIntakeDto> Intakes,
    IReadOnlyList<TraceJarLotDto> JarLots);
