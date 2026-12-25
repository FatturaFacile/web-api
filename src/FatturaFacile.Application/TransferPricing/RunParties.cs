// <copyright file="RunParties.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Intercompany;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TransferPricing;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>
/// Finds the intercompany party link of a recharge and guards the access of the user to every entity it writes into: the
/// recipient and the owner of the consolidation group (the provider is the active tenant).
/// </summary>
/// <param name="parties">The party links across tenants.</param>
/// <param name="links">The intercompany transactions across tenants.</param>
/// <param name="groups">The consolidation groups.</param>
/// <param name="scope">The entities of a group.</param>
/// <param name="directory">The entities the user can reach.</param>
/// <param name="tenantScope">The switch to the books of an entity.</param>
public sealed class RunParties(
    ICrossTenantReader<IntercompanyPartyLink> parties,
    ICrossTenantReader<IntercompanyTransactionLink> links,
    IRepository<ConsolidationGroup> groups,
    IntercompanyGroupScope scope,
    ConsolidationTenantDirectory directory,
    MemberTenantScope tenantScope)
{
    /// <summary>Gets the customer party link of the recipient of an agreement.</summary>
    /// <param name="agreement">The agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The party link.</returns>
    public Task<IntercompanyPartyLink> RequireAsync(TransferPricingAgreement agreement, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        return RequireCoreAsync(agreement, cancellationToken);
    }

    /// <summary>Gets the party link that covers an invoice that was already mirrored.</summary>
    /// <param name="transactionLinkId">The intercompany transaction of the invoice.</param>
    /// <param name="contactId">The customer of the invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The party link.</returns>
    public Task<IntercompanyPartyLink> ForTransactionAsync(Guid transactionLinkId, Guid contactId, CancellationToken cancellationToken) =>
        ForTransactionCoreAsync(transactionLinkId, contactId, cancellationToken);

    /// <summary>Runs work in the books of the owner of the consolidation group of a party link.</summary>
    /// <typeparam name="T">The type the work returns.</typeparam>
    /// <param name="party">The party link.</param>
    /// <param name="work">The work, given the group.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<T> InGroupAsync<T>(IntercompanyPartyLink party, Func<ConsolidationGroup, Task<T>> work, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(party);
        ArgumentNullException.ThrowIfNull(work);
        return tenantScope.RunAsAsync(party.TenantId!.Value, () => WithGroupAsync(party, work, cancellationToken));
    }

    private async Task<T> WithGroupAsync<T>(IntercompanyPartyLink party, Func<ConsolidationGroup, Task<T>> work, CancellationToken cancellationToken)
    {
        var group = await groups.GetByIdAsync(party.GroupId, cancellationToken).ConfigureAwait(false) ?? throw TransferPricingErrors.PartyLinkMissing();
        var entities = await scope.EntityIdsAsync(group, cancellationToken).ConfigureAwait(false);
        return entities.Contains(party.EntityTenantId) && entities.Contains(party.CounterpartyTenantId)
            ? await work(group).ConfigureAwait(false)
            : throw TransferPricingErrors.PartyLinkMissing();
    }

    private async Task<IntercompanyPartyLink> RequireCoreAsync(TransferPricingAgreement agreement, CancellationToken cancellationToken)
    {
        if (agreement.RecipientContactId is not { } contactId)
        {
            throw TransferPricingErrors.PartyLinkMissing();
        }

        var (provider, recipient) = (directory.ActiveTenantId!.Value, agreement.RecipientTenantId);
        var candidates = await parties.ListAsync(
            p => p.EntityTenantId == provider && p.ContactId == contactId && p.CounterpartyTenantId == recipient && p.Role == IntercompanyVocabulary.Customer,
            cancellationToken).ConfigureAwait(false);
        var party = candidates.OrderByDescending(p => p.GroupId == agreement.GroupId).ThenBy(p => p.CreatedAt).FirstOrDefault()
            ?? throw TransferPricingErrors.PartyLinkMissing();
        await EnsureAccessAsync(party, cancellationToken).ConfigureAwait(false);
        return party;
    }

    private async Task<IntercompanyPartyLink> ForTransactionCoreAsync(Guid transactionLinkId, Guid contactId, CancellationToken cancellationToken)
    {
        var link = (await links.ListAsync(l => l.Id == transactionLinkId, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw TransferPricingErrors.PartyLinkMissing();
        var (provider, recipient, groupId) = (directory.ActiveTenantId!.Value, link.MirrorTenantId, link.GroupId);
        var party = (await parties.ListAsync(
            p => p.GroupId == groupId && p.ContactId == contactId && p.Role == IntercompanyVocabulary.Customer,
            cancellationToken).ConfigureAwait(false))
            .FirstOrDefault(p => p.EntityTenantId == provider && p.CounterpartyTenantId == recipient) ?? throw TransferPricingErrors.PartyLinkMissing();
        await EnsureAccessAsync(party, cancellationToken).ConfigureAwait(false);
        return party;
    }

    private async Task EnsureAccessAsync(IntercompanyPartyLink party, CancellationToken cancellationToken)
    {
        // Checked before any tenant switch: inside the books of an entity that entity counts as accessible.
        foreach (var entity in new[] { party.CounterpartyTenantId, party.TenantId!.Value })
        {
            if (!await directory.IsAccessibleAsync(entity, cancellationToken).ConfigureAwait(false))
            {
                throw TransferPricingErrors.Forbidden();
            }
        }
    }
}
