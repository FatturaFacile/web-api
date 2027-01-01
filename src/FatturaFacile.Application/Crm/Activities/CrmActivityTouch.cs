// <copyright file="CrmActivityTouch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Crm.Activities;

/// <summary>Stamps the last interaction on the account or lead an activity refers to.</summary>
public sealed class CrmActivityTouch(IRepository<CrmAccount> accounts, IRepository<CrmLead> leads, IDateTimeProvider clock)
{
    /// <summary>Stamps the related record; saved by the caller.</summary>
    /// <param name="activity">The activity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task ApplyAsync(CrmActivity activity, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(activity);
        if (activity.RelatedId is not { } id)
        {
            return;
        }

        if (string.Equals(activity.RelatedType, CrmRelatedTypes.Account, StringComparison.Ordinal)
            && await accounts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { } account)
        {
            account.LastActivityAt = clock.UtcNow;
            accounts.Update(account);
        }
        else if (string.Equals(activity.RelatedType, CrmRelatedTypes.Lead, StringComparison.Ordinal)
            && await leads.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { } lead)
        {
            lead.LastActivityAt = clock.UtcNow;
            leads.Update(lead);
        }
    }
}
