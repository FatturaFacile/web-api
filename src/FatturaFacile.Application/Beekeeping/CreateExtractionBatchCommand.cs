// <copyright file="CreateExtractionBatchCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Opens an extraction batch from supers not yet extracted.
/// </summary>
/// <param name="IntakeIds">The intakes.</param>
/// <param name="ExtractedOn">The extraction date.</param>
/// <param name="BotanicalOrigin">The origin; required when the intakes differ.</param>
/// <param name="ExtractedKg">The extracted honey; the net weight of the intakes when omitted.</param>
/// <param name="HivesHarvested">The harvested hives; the live hives of the apiaries when omitted.</param>
/// <param name="TankCode">The maturation tank.</param>
/// <param name="ProcessNotes">The process notes.</param>
public sealed record CreateExtractionBatchCommand(
    IReadOnlyList<Guid?>? IntakeIds,
    DateOnly? ExtractedOn,
    string? BotanicalOrigin,
    decimal? ExtractedKg,
    int? HivesHarvested,
    string? TankCode,
    string? ProcessNotes) : ICommand<ExtractionBatchDto>;
