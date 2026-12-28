// <copyright file="CourseSuspensionPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The body of a course pause.</summary>
/// <param name="StartsOn">The first day.</param>
/// <param name="EndsOn">The last day.</param>
/// <param name="Reason">The reason.</param>
public sealed record CourseSuspensionPayload(
    [property: JsonPropertyName("starts_on")] DateOnly? StartsOn,
    [property: JsonPropertyName("ends_on")] DateOnly? EndsOn,
    [property: JsonPropertyName("reason")] string? Reason);
