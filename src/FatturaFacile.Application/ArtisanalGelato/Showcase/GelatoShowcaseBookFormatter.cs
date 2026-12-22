// <copyright file="GelatoShowcaseBookFormatter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.ArtisanalGelato;

namespace FatturaFacile.Application.ArtisanalGelato.Showcase;

/// <summary>
/// Projects a <see cref="GelatoShowcaseIngredientBook"/> into a <see cref="GelatoShowcaseBookViewDto"/>,
/// optionally filtering to a single requested locale.
/// </summary>
internal static class GelatoShowcaseBookFormatter
{
    /// <summary>Formats the book payload into a view DTO.</summary>
    /// <param name="book">The published showcase book entity.</param>
    /// <param name="locale">Optional locale filter.</param>
    /// <param name="publicUrls">Optional signed public URLs.</param>
    /// <returns>The formatted book view DTO.</returns>
    public static GelatoShowcaseBookViewDto Format(
        GelatoShowcaseIngredientBook book,
        string? locale,
        IReadOnlyDictionary<string, string>? publicUrls = null)
    {
        var allBooks = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(book.PayloadJson)
            ?? [with(StringComparer.Ordinal)];

        IReadOnlyDictionary<string, JsonElement> filtered = allBooks;
        if (!string.IsNullOrWhiteSpace(locale) && allBooks.TryGetValue(locale.Trim(), out var single))
        {
            filtered = new Dictionary<string, JsonElement>(StringComparer.Ordinal) { [locale.Trim()] = single };
        }

        return new GelatoShowcaseBookViewDto
        {
            LocationKey = book.LocationKey,
            Jurisdiction = book.Jurisdiction,
            Version = book.Version,
            PublishedAt = book.PublishedAt,
            Books = filtered,
            PublicUrls = publicUrls,
        };
    }
}
