// <copyright file="ITaricCodeSearch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;

namespace FatturaFacile.Application.Catalog.CustomsTaric;

/// <summary>
/// Text search over the tariff codes: the code and the stored descriptions of every locale. It is a port because the
/// descriptions are a JSON text column that only the persistence layer can search.
/// </summary>
public interface ITaricCodeSearch
{
    /// <summary>
    /// Keeps the codes whose code or descriptions contain a text (case-insensitive).
    /// </summary>
    /// <param name="source">The query to narrow.</param>
    /// <param name="text">The text to find (not blank).</param>
    /// <returns>The narrowed query.</returns>
    public IQueryable<CustomsTaricCode> Search(IQueryable<CustomsTaricCode> source, string text);
}
