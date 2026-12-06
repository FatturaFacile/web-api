// <copyright file="LedgerAccountTreeBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Accounts;

/// <summary>
/// Builds the unlimited-depth account tree from a flat, code-ordered list of nodes (Laravel "GetAccountTreeHandler"): the depth
/// of a node is its depth in the built tree, a search keeps the matching nodes and their ancestors, and a node whose parent is not
/// in the list is promoted to the top level together with its own sub-accounts.
/// </summary>
public static class LedgerAccountTreeBuilder
{
    private static readonly Guid RootKey = Guid.Empty;

    /// <summary>
    /// Builds the tree.
    /// </summary>
    /// <param name="flat">The nodes, ordered by account code, without children.</param>
    /// <param name="search">The text to look for in the code, the name and the statutory code, when any.</param>
    /// <param name="storedMaxDepth">The deepest stored level of the nodes.</param>
    /// <returns>The top-level nodes and the depth of the deepest node.</returns>
    public static (IReadOnlyList<LedgerAccountTreeNodeDto> Roots, int MaxDepth) Build(IReadOnlyList<LedgerAccountTreeNodeDto> flat, string? search, int storedMaxDepth)
    {
        ArgumentNullException.ThrowIfNull(flat);
        var nodes = new Dictionary<Guid, LedgerAccountTreeNodeDto>();
        var childrenByParent = new Dictionary<Guid, List<Guid>>();
        var parentOrder = new List<Guid>();
        foreach (var node in flat.Where(n => !nodes.ContainsKey(n.Id)))
        {
            nodes[node.Id] = node;
            var parentKey = node.ParentAccountId ?? RootKey;
            if (!childrenByParent.TryGetValue(parentKey, out var siblings))
            {
                siblings = [];
                childrenByParent[parentKey] = siblings;
                parentOrder.Add(parentKey);
            }

            siblings.Add(node.Id);
        }

        var term = search?.Trim().ToLowerInvariant() ?? string.Empty;
        var maxDepth = storedMaxDepth;
        var roots = Branch(RootKey, 1, nodes, childrenByParent, term, ref maxDepth);
        foreach (var parentKey in parentOrder.Where(p => p != RootKey && !nodes.ContainsKey(p)))
        {
            roots.AddRange(Branch(parentKey, 1, nodes, childrenByParent, term, ref maxDepth));
        }

        return (roots, maxDepth);
    }

    private static bool Matches(LedgerAccountTreeNodeDto node, string term) =>
        node.AccountCode.ToLowerInvariant().Contains(term, StringComparison.Ordinal)
        || node.AccountName.ToLowerInvariant().Contains(term, StringComparison.Ordinal)
        || (node.StatutoryCode ?? string.Empty).ToLowerInvariant().Contains(term, StringComparison.Ordinal);

    private static List<LedgerAccountTreeNodeDto> Branch(
        Guid parent,
        int depth,
        Dictionary<Guid, LedgerAccountTreeNodeDto> nodes,
        Dictionary<Guid, List<Guid>> childrenByParent,
        string term,
        ref int maxDepth)
    {
        var branch = new List<LedgerAccountTreeNodeDto>();
        if (!childrenByParent.TryGetValue(parent, out var childIds))
        {
            return branch;
        }

        foreach (var childId in childIds)
        {
            maxDepth = Math.Max(maxDepth, depth);
            var children = Branch(childId, depth + 1, nodes, childrenByParent, term, ref maxDepth);
            var node = nodes[childId];
            if (term.Length > 0 && !Matches(node, term) && children.Count == 0)
            {
                continue;
            }

            branch.Add(node with { Level = depth, Children = children });
        }

        return branch;
    }
}
