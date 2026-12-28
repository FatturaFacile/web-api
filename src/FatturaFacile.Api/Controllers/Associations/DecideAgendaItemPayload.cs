// <copyright file="DecideAgendaItemPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The decision of the board.</summary>
/// <param name="Approved">Whether approved.</param>
/// <param name="Notes">The notes.</param>
public sealed record DecideAgendaItemPayload(
    [property: JsonPropertyName("approved")] bool? Approved,
    [property: JsonPropertyName("notes")] string? Notes);
