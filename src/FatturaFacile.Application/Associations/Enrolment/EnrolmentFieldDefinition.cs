// <copyright file="EnrolmentFieldDefinition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Enrolment;

/// <summary>An extra field of a form.</summary>
/// <param name="Code">The code.</param>
/// <param name="Label">The label.</param>
/// <param name="Type">"text", "number", "date", "boolean" or "select".</param>
/// <param name="Required">Whether it is required.</param>
/// <param name="Options">The choices of a select.</param>
public sealed record EnrolmentFieldDefinition(
    [property: JsonPropertyName("code")] string Code,
    [property: JsonPropertyName("label")] string? Label,
    [property: JsonPropertyName("type")] string? Type,
    [property: JsonPropertyName("required")] bool Required,
    [property: JsonPropertyName("options")] IReadOnlyList<string>? Options);
