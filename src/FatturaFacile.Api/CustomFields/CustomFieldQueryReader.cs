// <copyright file="CustomFieldQueryReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CustomFields;

namespace FatturaFacile.Api.CustomFields;

/// <summary>Reads the custom field parameters of a list from the query string.</summary>
public static class CustomFieldQueryReader
{
    /// <summary>Reads "cf_filter" and "cf_sort".</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The parameters.</returns>
    public static CustomFieldListQuery Read(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return CustomFieldListQuery.Parse(query.Select(p => KeyValuePair.Create(p.Key, (IReadOnlyList<string?>)[.. p.Value])));
    }
}
