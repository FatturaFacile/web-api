// <copyright file="ContactHierarchyWalker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Insights;

/// <summary>
/// Walks the parent/child links of the contacts of the active tenant, with a depth cap and cycle protection.
/// </summary>
/// <param name="contacts">The contact repository.</param>
public sealed class ContactHierarchyWalker(IRepository<Contact> contacts)
{
    /// <summary>
    /// The deepest level walked in either direction.
    /// </summary>
    public const int MaxDepth = 10;

    /// <summary>
    /// Gets the ancestors of a contact, from the root down to its parent.
    /// </summary>
    /// <param name="contact">The contact.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ancestors.</returns>
    public Task<IReadOnlyList<Contact>> AncestorsAsync(Contact contact, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contact);
        return WalkUpAsync(contact, cancellationToken);
    }

    /// <summary>
    /// Gets the descendant tree of a contact.
    /// </summary>
    /// <param name="contact">The root of the tree.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tree.</returns>
    public Task<ContactTreeNodeDto> TreeAsync(Contact contact, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contact);
        return BuildAsync(contact, depth: 0, [contact.Id], cancellationToken);
    }

    /// <summary>
    /// Gets the identifiers of a contact and of all its descendants.
    /// </summary>
    /// <param name="contact">The root contact.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifiers, the root first.</returns>
    public Task<IReadOnlyList<Guid>> GroupIdsAsync(Contact contact, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contact);
        return CollectGroupAsync(contact, cancellationToken);
    }

    private static void Flatten(ContactTreeNodeDto node, List<Guid> ids)
    {
        ids.Add(node.Id);
        foreach (var child in node.Children)
        {
            Flatten(child, ids);
        }
    }

    private async Task<IReadOnlyList<Contact>> WalkUpAsync(Contact contact, CancellationToken cancellationToken)
    {
        var chain = new List<Contact>();
        var visited = new HashSet<Guid> { contact.Id };
        var parentId = contact.ParentId;
        while (parentId is { } id && chain.Count < MaxDepth && visited.Add(id))
        {
            var parent = await contacts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
            if (parent is null)
            {
                break;
            }

            chain.Add(parent);
            parentId = parent.ParentId;
        }

        chain.Reverse();
        return chain;
    }

    private async Task<IReadOnlyList<Guid>> CollectGroupAsync(Contact contact, CancellationToken cancellationToken)
    {
        var tree = await TreeAsync(contact, cancellationToken).ConfigureAwait(false);
        var ids = new List<Guid>();
        Flatten(tree, ids);
        return ids;
    }

    private async Task<ContactTreeNodeDto> BuildAsync(Contact contact, int depth, HashSet<Guid> visited, CancellationToken cancellationToken)
    {
        var children = new List<ContactTreeNodeDto>();
        if (depth < MaxDepth)
        {
            var parentId = contact.Id;
            var rows = await contacts.ListAsync(c => c.ParentId == parentId, cancellationToken).ConfigureAwait(false);
            foreach (var child in rows.OrderBy(c => c.CompanyName, StringComparer.Ordinal).ThenBy(c => c.Id))
            {
                if (visited.Add(child.Id))
                {
                    children.Add(await BuildAsync(child, depth + 1, visited, cancellationToken).ConfigureAwait(false));
                }
            }
        }

        return new ContactTreeNodeDto(contact.Id, contact.DisplayName, contact.Type, contact.Country, contact.ParentId, contact.HierarchyType, children);
    }
}
