// <copyright file="FeeStandingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>The state of the fees of a person at a glance.</summary>
/// <param name="Standing">settled, attention or overdue.</param>
/// <param name="Color">green, orange or red.</param>
public sealed record FeeStandingDto(
    [property: JsonPropertyName("standing")] string Standing,
    [property: JsonPropertyName("color")] string Color);
