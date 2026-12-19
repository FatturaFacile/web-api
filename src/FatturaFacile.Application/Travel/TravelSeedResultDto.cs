// <copyright file="TravelSeedResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Travel;

/// <summary>The rows added by the reference rates.</summary>
/// <param name="PerDiemCreated">The per-diem rows created.</param>
/// <param name="MileageCreated">The mileage rows created.</param>
public sealed record TravelSeedResultDto(int PerDiemCreated, int MileageCreated);
