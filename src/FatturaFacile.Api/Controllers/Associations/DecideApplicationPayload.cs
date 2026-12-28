// <copyright file="DecideApplicationPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The body of a decision on an application.</summary>
/// <param name="Reference">The reference of the decision.</param>
/// <param name="Notes">The notes.</param>
public sealed record DecideApplicationPayload(
    [property: JsonPropertyName("reference")] string? Reference,
    [property: JsonPropertyName("notes")] string? Notes);
