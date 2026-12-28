// <copyright file="VarroaCountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// A mite drop count.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="HiveId">The hive.</param>
/// <param name="TreatmentId">The treatment.</param>
/// <param name="CountedOn">The counting day.</param>
/// <param name="CountType">The count type.</param>
/// <param name="MitesPerDay">The mites per day.</param>
public sealed record VarroaCountDto(
    Guid Id,
    Guid HiveId,
    Guid? TreatmentId,
    DateOnly CountedOn,
    string CountType,
    decimal MitesPerDay);
