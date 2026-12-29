// <copyright file="AgendaItemPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The body of a point of the agenda.</summary>
/// <param name="Title">The title.</param>
/// <param name="Description">The description.</param>
public sealed record AgendaItemPayload(
    [property: JsonPropertyName("title")] string? Title,
    [property: JsonPropertyName("description")] string? Description);
