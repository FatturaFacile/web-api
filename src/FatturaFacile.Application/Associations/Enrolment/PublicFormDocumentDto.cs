// <copyright file="PublicFormDocumentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Enrolment;

/// <summary>A document of a public form.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Title">The title.</param>
/// <param name="Mode">The mode.</param>
/// <param name="HasTemplate">Whether a template can be downloaded.</param>
public sealed record PublicFormDocumentDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("mode")] string Mode,
    [property: JsonPropertyName("has_template")] bool HasTemplate);
