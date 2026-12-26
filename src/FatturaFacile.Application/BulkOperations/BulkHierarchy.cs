// <copyright file="BulkHierarchy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Refuses parent links that close a loop.</summary>
public static class BulkHierarchy
{
    /// <summary>Checks that a record is not an ancestor of its new parent.</summary>
    /// <param name="id">The record.</param>
    /// <param name="parentId">The new parent.</param>
    /// <param name="parents">The parent of every record.</param>
    /// <exception cref="BusinessRuleViolationException">The link closes a loop.</exception>
    public static void Ensure(Guid id, Guid? parentId, IReadOnlyDictionary<Guid, Guid?> parents)
    {
        ArgumentNullException.ThrowIfNull(parents);
        var seen = new HashSet<Guid>();
        for (var current = parentId; current is { } next && seen.Add(next); current = parents.GetValueOrDefault(next))
        {
            if (next == id)
            {
                throw new BusinessRuleViolationException("bulk_parent_loop", "A record cannot be placed below itself.");
            }
        }
    }
}
