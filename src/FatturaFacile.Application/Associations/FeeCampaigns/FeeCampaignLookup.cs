// <copyright file="FeeCampaignLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>Finds a campaign of the company.</summary>
public static class FeeCampaignLookup
{
    /// <summary>Gets a tracked campaign.</summary>
    /// <param name="campaigns">The campaigns.</param>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The campaign.</returns>
    public static Task<AssociationFeeCampaign> RequireAsync(IRepository<AssociationFeeCampaign> campaigns, Guid id, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(campaigns);
        return RequireCoreAsync(campaigns, id, cancellationToken);
    }

    private static async Task<AssociationFeeCampaign> RequireCoreAsync(IRepository<AssociationFeeCampaign> campaigns, Guid id, CancellationToken cancellationToken) =>
        await campaigns.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Fee campaign not found.");
}
