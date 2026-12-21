// <copyright file="VerifyAccessResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Access;

/// <summary>
/// Real-time access verification result returned to a QR/badge reader.
/// </summary>
/// <param name="Decision">The access decision ("allow" or "deny").</param>
/// <param name="ReasonCode">The machine-readable reason code.</param>
/// <param name="Area">The access area code.</param>
/// <param name="Occupancy">The current number of members inside the area.</param>
/// <param name="Capacity">The optional maximum area capacity.</param>
public sealed record VerifyAccessResultDto(
    [property: JsonPropertyName("decision")] string Decision,
    [property: JsonPropertyName("reason_code")] string ReasonCode,
    [property: JsonPropertyName("area")] string Area,
    [property: JsonPropertyName("occupancy")] int Occupancy,
    [property: JsonPropertyName("capacity")] int? Capacity);
