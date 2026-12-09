// <copyright file="CommissionAgentDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.AgentCommissions.Ledger;

/// <summary>
/// Finds the agent of a sale: the sales representative of an invoice, the active profile of that representative and the active
/// profile of its parent.
/// </summary>
/// <param name="orders">The sales orders.</param>
/// <param name="representatives">The sales representatives.</param>
/// <param name="profiles">The agent profiles.</param>
public sealed class CommissionAgentDirectory(
    IRepository<SalesOrder> orders,
    IRepository<SalesRepresentative> representatives,
    IRepository<AgentProfile> profiles)
{
    /// <summary>
    /// Gets the sales representative of an invoice: the one on the invoice, or on its order. "sales_rep_id" is not constrained to
    /// a table, so it is read as a representative and then as the user of one.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The representative, or <see langword="null"/> when the invoice has none.</returns>
    public Task<SalesRepresentative?> RepresentativeOfAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return RepresentativeCoreAsync(invoice, cancellationToken);
    }

    /// <summary>Gets the active agent profile of a sales representative.</summary>
    /// <param name="representative">The representative.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The profile, or <see langword="null"/> when the representative has no active profile.</returns>
    public Task<AgentProfile?> ActiveProfileOfAsync(SalesRepresentative representative, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(representative);
        return ActiveProfileCoreAsync(representative.Id, cancellationToken);
    }

    /// <summary>Gets the active parent profile of a sub-agent.</summary>
    /// <param name="profile">The profile of the sub-agent.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parent, or <see langword="null"/> when the agent has none or it is not active.</returns>
    public Task<AgentProfile?> ActiveParentOfAsync(AgentProfile profile, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return profile.ParentAgentProfileId is { } parentId
            ? ActiveProfileByIdAsync(parentId, cancellationToken)
            : Task.FromResult<AgentProfile?>(null);
    }

    private async Task<AgentProfile?> ActiveProfileCoreAsync(Guid representativeId, CancellationToken cancellationToken) =>
        (await profiles.ListAsync(p => p.SalesRepresentativeId == representativeId && p.IsActive, cancellationToken).ConfigureAwait(false)).FirstOrDefault();

    private async Task<AgentProfile?> ActiveProfileByIdAsync(Guid id, CancellationToken cancellationToken) =>
        (await profiles.ListAsync(p => p.Id == id && p.IsActive, cancellationToken).ConfigureAwait(false)).FirstOrDefault();

    private async Task<SalesRepresentative?> RepresentativeCoreAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        var declared = invoice.SalesRepId;
        if (declared is null && invoice.SalesOrderId is { } orderId)
        {
            declared = (await orders.ListAsync(o => o.Id == orderId, cancellationToken).ConfigureAwait(false)).SingleOrDefault()?.SalesRepId;
        }

        if (declared is not { } id)
        {
            return null;
        }

        var matches = await representatives.ListAsync(r => r.Id == id || r.UserId == id, cancellationToken).ConfigureAwait(false);
        return matches.FirstOrDefault(r => r.Id == id) ?? matches.FirstOrDefault();
    }
}
