// <copyright file="RecordSuperIntakeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Records a super intake; refused while the apiary has hives in a withdrawal period.
/// </summary>
/// <param name="ApiaryId">The apiary.</param>
/// <param name="HarvestedOn">The harvest date.</param>
/// <param name="BotanicalOrigin">The botanical origin.</param>
/// <param name="SupersCount">The number of supers.</param>
/// <param name="GrossWeightKg">The gross weight.</param>
/// <param name="NetWeightKg">The net weight.</param>
/// <param name="Notes">Free notes.</param>
public sealed record RecordSuperIntakeCommand(
    Guid? ApiaryId,
    DateOnly? HarvestedOn,
    string? BotanicalOrigin,
    int? SupersCount,
    decimal? GrossWeightKg,
    decimal? NetWeightKg,
    string? Notes) : ICommand<SuperIntakeDto>;
