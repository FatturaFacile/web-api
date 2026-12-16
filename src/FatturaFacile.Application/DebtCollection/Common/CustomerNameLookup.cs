// <copyright file="CustomerNameLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.Common;

/// <summary>Finds the names of the customers that the lists of the legal side show.</summary>
/// <param name="contacts">The customers.</param>
public sealed class CustomerNameLookup(IRepository<Contact> contacts)
{
    /// <summary>Finds the names of some customers.</summary>
    /// <param name="customerIds">The customers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The name of each customer that still exists.</returns>
    public Task<IReadOnlyDictionary<Guid, string>> NamesAsync(IEnumerable<Guid> customerIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(customerIds);
        return NamesCoreAsync(customerIds, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, string>> NamesCoreAsync(IEnumerable<Guid> customerIds, CancellationToken cancellationToken)
    {
        var ids = customerIds.Distinct().ToList();
        if (ids.Count == 0)
        {
            return new Dictionary<Guid, string>();
        }

        var found = await contacts.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        return found.ToDictionary(c => c.Id, CustomerNames.Of);
    }
}
