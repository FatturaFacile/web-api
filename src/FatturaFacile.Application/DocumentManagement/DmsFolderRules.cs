// <copyright file="DmsFolderRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>The rules a folder must follow when it is created or changed: a real parent that is not below the folder, and a name no sibling has.</summary>
/// <param name="folders">The folders.</param>
public sealed class DmsFolderRules(IRepository<DmsFolder> folders)
{
    /// <summary>Checks the parent and the name of a folder.</summary>
    /// <param name="id">The folder being changed; empty for a new folder.</param>
    /// <param name="name">The trimmed name.</param>
    /// <param name="parentId">The parent folder.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The parent is invalid or the name is taken.</exception>
    public Task EnsureValidAsync(Guid? id, string name, Guid? parentId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(name);
        return EnsureValidCoreAsync(id, name, parentId, cancellationToken);
    }

    private static bool IsSelfOrBelow(Dictionary<Guid, DmsFolder> byId, Guid parent, Guid? id)
    {
        if (id is not { } self)
        {
            return false;
        }

        var seen = new HashSet<Guid>();
        Guid? current = parent;
        while (current is { } step && seen.Add(step))
        {
            if (step == self)
            {
                return true;
            }

            current = byId.TryGetValue(step, out var folder) ? folder.ParentId : null;
        }

        return false;
    }

    private async Task EnsureValidCoreAsync(Guid? id, string name, Guid? parentId, CancellationToken cancellationToken)
    {
        var rows = await folders.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        if (parentId is { } parent)
        {
            var byId = rows.ToDictionary(f => f.Id);
            if (!byId.ContainsKey(parent) || IsSelfOrBelow(byId, parent, id))
            {
                throw DmsFolderErrors.ParentInvalid();
            }
        }

        if (rows.Any(f => f.Id != id && f.ParentId == parentId && string.Equals(f.Name, name, StringComparison.OrdinalIgnoreCase)))
        {
            throw DmsFolderErrors.NameTaken();
        }
    }
}
