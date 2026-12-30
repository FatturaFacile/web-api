// <copyright file="LegalBookDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Books;

/// <summary>A book of the association as rows.</summary>
/// <param name="Book">The book.</param>
/// <param name="Title">The localized title.</param>
/// <param name="Year">The year.</param>
/// <param name="Headers">The localized column headers.</param>
/// <param name="Rows">The rows.</param>
public sealed record LegalBookDto(
    [property: JsonPropertyName("book")] string Book,
    [property: JsonPropertyName("title")] string Title,
    [property: JsonPropertyName("year")] int? Year,
    [property: JsonPropertyName("headers")] IReadOnlyList<string> Headers,
    [property: JsonPropertyName("rows")] IReadOnlyList<IReadOnlyList<object?>> Rows);
