// <copyright file="AccountHierarchy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// Rules of the account hierarchy: cycle prevention and the refresh of depth and path after a move or a recode (Laravel
/// "ChartOfAccountService::assertNoCycle" and "ChartOfAccount::syncSubtreeHierarchy").
/// </summary>
public static class AccountHierarchy
{
    /// <summary>
    /// Determines whether placing an account under a parent would make the account its own ancestor.
    /// </summary>
    /// <param name="accountId">The account to place.</param>
    /// <param name="parentId">The wanted parent.</param>
    /// <param name="parents">The parent of every account of the tenant (null for a root).</param>
    /// <returns><see langword="true"/> when the parent is the account itself or one of its descendants.</returns>
    public static bool CreatesCycle(Guid accountId, Guid parentId, IReadOnlyDictionary<Guid, Guid?> parents)
    {
        ArgumentNullException.ThrowIfNull(parents);
        var seen = new HashSet<Guid>();
        Guid? current = parentId;
        while (current is { } id && seen.Add(id))
        {
            if (id == accountId)
            {
                return true;
            }

            current = parents.TryGetValue(id, out var next) ? next : null;
        }

        return false;
    }

    /// <summary>
    /// Recomputes the depth and the path of every descendant of an account, top down.
    /// </summary>
    /// <param name="root">The account whose own depth and path are already up to date.</param>
    /// <param name="accounts">The accounts of the tenant (the root and unrelated ones are ignored).</param>
    /// <returns>The descendants that were refreshed.</returns>
    public static IReadOnlyList<LedgerAccount> RefreshSubtree(LedgerAccount root, IEnumerable<LedgerAccount> accounts)
    {
        ArgumentNullException.ThrowIfNull(root);
        ArgumentNullException.ThrowIfNull(accounts);
        var children = accounts
            .Where(a => a.ParentAccountId is not null)
            .ToLookup(a => a.ParentAccountId!.Value);
        var refreshed = new List<LedgerAccount>();
        Refresh(root, children, [root.Id], refreshed);
        return refreshed;
    }

    private static void Refresh(LedgerAccount parent, ILookup<Guid, LedgerAccount> children, HashSet<Guid> visited, List<LedgerAccount> refreshed)
    {
        foreach (var child in children[parent.Id].OrderBy(a => a.AccountCode, StringComparer.Ordinal))
        {
            if (!visited.Add(child.Id))
            {
                continue;
            }

            child.PlaceUnder(parent);
            refreshed.Add(child);
            Refresh(child, children, visited, refreshed);
        }
    }
}
