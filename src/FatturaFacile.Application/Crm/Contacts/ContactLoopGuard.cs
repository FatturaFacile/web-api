// <copyright file="ContactLoopGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Contacts;

/// <summary>
/// Prevents loops in the contact hierarchy: a contact cannot descend from itself.
/// </summary>
/// <param name="contacts">The contact repository.</param>
public sealed class ContactLoopGuard(IRepository<Contact> contacts)
{
    /// <summary>
    /// The deepest hierarchy walked before the chain is considered a loop.
    /// </summary>
    public const int MaxDepth = 50;

    /// <summary>
    /// Determines whether assigning a parent to a contact would create a loop.
    /// </summary>
    /// <param name="contactId">The contact that receives the parent.</param>
    /// <param name="parentId">The prospective parent.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the parent is the contact itself or one of its descendants.</returns>
    public async Task<bool> WouldLoopAsync(Guid contactId, Guid parentId, CancellationToken cancellationToken)
    {
        Guid? current = parentId;
        for (var depth = 0; current is { } id && depth < MaxDepth; depth++)
        {
            if (id == contactId)
            {
                return true;
            }

            var contact = await contacts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
            current = contact?.ParentId;
        }

        return current is not null;
    }
}
