// <copyright file="RecordVarroaCountCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Records a mite drop count of a hive.
/// </summary>
/// <param name="HiveId">The hive.</param>
/// <param name="TreatmentId">The treatment the count follows.</param>
/// <param name="CountedOn">The counting day.</param>
/// <param name="CountType">The count type.</param>
/// <param name="MitesPerDay">The mites per day.</param>
public sealed record RecordVarroaCountCommand(
    Guid? HiveId,
    Guid? TreatmentId,
    DateOnly? CountedOn,
    string? CountType,
    decimal? MitesPerDay) : ICommand<VarroaCountCreatedDto>;
