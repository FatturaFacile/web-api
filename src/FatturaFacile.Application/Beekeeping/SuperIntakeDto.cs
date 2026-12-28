// <copyright file="SuperIntakeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// A super intake.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="ApiaryId">The apiary.</param>
/// <param name="ExtractionBatchId">The extraction batch.</param>
/// <param name="HarvestedOn">The harvest date.</param>
/// <param name="BotanicalOrigin">The botanical origin.</param>
/// <param name="SupersCount">The number of supers.</param>
/// <param name="GrossWeightKg">The gross weight.</param>
/// <param name="NetWeightKg">The net weight.</param>
/// <param name="Notes">Free notes.</param>
public sealed record SuperIntakeDto(
    Guid Id,
    Guid ApiaryId,
    Guid? ExtractionBatchId,
    DateOnly HarvestedOn,
    string BotanicalOrigin,
    int SupersCount,
    decimal GrossWeightKg,
    decimal NetWeightKg,
    string? Notes);
