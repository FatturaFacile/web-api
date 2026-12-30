// <copyright file="AreaFeesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.MemberRecords;

/// <summary>The fees and the standing of a member.</summary>
/// <param name="Standing">The standing.</param>
/// <param name="Color">The color of the standing.</param>
/// <param name="Assignments">The fees, the latest first.</param>
public sealed record AreaFeesDto(
    [property: JsonPropertyName("standing")] string Standing,
    [property: JsonPropertyName("color")] string Color,
    [property: JsonPropertyName("assignments")] IReadOnlyList<AreaFeeAssignmentDto> Assignments);
