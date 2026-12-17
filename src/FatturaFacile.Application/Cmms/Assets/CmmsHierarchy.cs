// <copyright file="CmmsHierarchy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Assets;

/// <summary>The parent links of the assets of the tenant, from which paths and depths are computed.</summary>
/// <param name="parents">The parent of every asset.</param>
public sealed class CmmsHierarchy(IReadOnlyDictionary<Guid, Guid?> parents)
{
    /// <summary>Gets the ancestors of an asset followed by the asset itself.</summary>
    /// <param name="id">The asset.</param>
    /// <returns>The identifiers, from the root.</returns>
    public IReadOnlyList<Guid> Chain(Guid id)
    {
        var chain = new List<Guid> { id };
        var seen = new HashSet<Guid> { id };
        var current = id;
        while (parents.TryGetValue(current, out var parent) && parent is { } next && parents.ContainsKey(next) && seen.Add(next))
        {
            chain.Insert(0, next);
            current = next;
        }

        return chain;
    }

    /// <summary>Gets the number of direct children of an asset.</summary>
    /// <param name="id">The asset.</param>
    /// <returns>The number.</returns>
    public int Children(Guid id) => parents.Values.Count(x => x == id);
}
