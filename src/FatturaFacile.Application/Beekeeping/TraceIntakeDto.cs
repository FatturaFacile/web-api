// <copyright file="TraceIntakeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// A super intake in a trace.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="HarvestedOn">The harvest date.</param>
/// <param name="BotanicalOrigin">The botanical origin.</param>
/// <param name="SupersCount">The number of supers.</param>
/// <param name="NetWeightKg">The net weight.</param>
/// <param name="Apiary">The apiary.</param>
/// <param name="LastTreatments">The last treatments before the harvest; only on a backward trace.</param>
public sealed record TraceIntakeDto(
    Guid Id,
    DateOnly HarvestedOn,
    string BotanicalOrigin,
    int SupersCount,
    decimal NetWeightKg,
    TraceApiaryDto? Apiary,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<TraceTreatmentDto>? LastTreatments);
