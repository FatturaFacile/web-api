// <copyright file="ArchiveEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Books;

/// <summary>A hit of the archive search.</summary>
/// <param name="Type">meeting, minutes or protocol.</param>
/// <param name="Id">The identifier.</param>
/// <param name="Date">The date.</param>
/// <param name="Title">The title.</param>
/// <param name="Reference">The body or number.</param>
public sealed record ArchiveEntryDto(
    [property: JsonPropertyName("type")] string Type,
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("date")] DateOnly? Date,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("reference")] string? Reference);
