// <copyright file="PublicEnrolmentFormDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Enrolment;

/// <summary>A public enrolment form.</summary>
/// <param name="Association">The company name.</param>
/// <param name="Title">The title.</param>
/// <param name="Description">The description.</param>
/// <param name="IsOpen">Whether applications are accepted.</param>
/// <param name="Fields">The extra fields.</param>
/// <param name="Documents">The documents.</param>
public sealed record PublicEnrolmentFormDto(
    [property: JsonPropertyName("association")] string Association,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("description")] string? Description,
    [property: JsonPropertyName("is_open")] bool IsOpen,
    [property: JsonPropertyName("fields")] IReadOnlyList<EnrolmentFieldDefinition> Fields,
    [property: JsonPropertyName("documents")] IReadOnlyList<PublicFormDocumentDto> Documents);
