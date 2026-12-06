// <copyright file="EfTaricCodeSearch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Catalog.CustomsTaric;
using FatturaFacile.Domain.Catalog;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Catalog;

/// <summary>
/// Searches the code and the JSON descriptions of the tariff codes with a case-insensitive SQL "LIKE".
/// </summary>
public sealed class EfTaricCodeSearch : ITaricCodeSearch
{
    private const string EscapeCharacter = "!";

    /// <inheritdoc/>
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    public IQueryable<CustomsTaricCode> Search(IQueryable<CustomsTaricCode> source, string text)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentException.ThrowIfNullOrWhiteSpace(text);
        var pattern = "%" + Escape(text.ToLowerInvariant()) + "%";
        return source.Where(c =>
            EF.Functions.Like(c.Code.ToLower(), pattern, EscapeCharacter)
            || EF.Functions.Like(EF.Property<string>(c, "_descriptionJson").ToLower(), pattern, EscapeCharacter));
    }

    private static string Escape(string text) => text
        .Replace(EscapeCharacter, EscapeCharacter + EscapeCharacter, StringComparison.Ordinal)
        .Replace("%", EscapeCharacter + "%", StringComparison.Ordinal)
        .Replace("_", EscapeCharacter + "_", StringComparison.Ordinal);
}
