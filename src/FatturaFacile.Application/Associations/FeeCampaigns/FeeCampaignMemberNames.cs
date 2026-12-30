// <copyright file="FeeCampaignMemberNames.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>Reads the contacts behind members, for names and debtor addresses.</summary>
/// <param name="contacts">The contacts.</param>
public sealed class FeeCampaignMemberNames(IRepository<Contact> contacts)
{
    /// <summary>The contacts of the members, by member.</summary>
    /// <param name="members">The members.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contacts.</returns>
    public Task<IReadOnlyDictionary<Guid, Contact>> ByMemberAsync(IReadOnlyCollection<AssociationMember> members, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(members);
        return ByMemberCoreAsync(members, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, Contact>> ByMemberCoreAsync(IReadOnlyCollection<AssociationMember> members, CancellationToken cancellationToken)
    {
        var ids = members.Select(m => m.ContactId).Distinct().ToList();
        var cards = (await contacts.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        return members.Where(m => cards.ContainsKey(m.ContactId)).ToDictionary(m => m.Id, m => cards[m.ContactId]);
    }
}
