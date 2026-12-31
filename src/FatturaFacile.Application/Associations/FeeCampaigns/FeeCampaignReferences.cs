// <copyright file="FeeCampaignReferences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>Checks the membership types a request names.</summary>
public static class FeeCampaignReferences
{
    /// <summary>Refuses a membership type that does not exist.</summary>
    /// <param name="types">The membership types.</param>
    /// <param name="ids">The identifiers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="RequestValidationException">A type does not exist.</exception>
    public static Task EnsureTypesAsync(IRepository<AssociationMembershipType> types, IReadOnlyList<Guid>? ids, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(types);
        return ids is { Count: > 0 } ? CheckAsync(types, ids, cancellationToken) : Task.CompletedTask;
    }

    private static async Task CheckAsync(IRepository<AssociationMembershipType> types, IReadOnlyList<Guid> ids, CancellationToken cancellationToken)
    {
        var distinct = ids.Distinct().ToList();
        if (await types.CountAsync(t => distinct.Contains(t.Id), cancellationToken).ConfigureAwait(false) != distinct.Count)
        {
            throw RequestValidationException.ForField("membership_type_ids", "The selected membership_type_ids does not exist.");
        }
    }
}
