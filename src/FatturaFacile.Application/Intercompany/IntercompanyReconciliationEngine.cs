// <copyright file="IntercompanyReconciliationEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Document level reconciliation of the reciprocal balances of a group: every open document an entity issued to another
/// against the supplier document the counterparty booked. A document is matched with the recorded mirror, else with the
/// supplier document of the same number, else with one of the same currency within the amount and date tolerances. Supplier
/// documents nothing explains stay as missing counterparts. Nothing is written in the books of the entities.
/// </summary>
/// <param name="repositories">The reconciliation records.</param>
/// <param name="books">The documents of the entities.</param>
/// <param name="comparer">The classification.</param>
/// <param name="netted">The netted amounts.</param>
/// <param name="settings">The group settings.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class IntercompanyReconciliationEngine(
    IntercompanyReconciliationRepositories repositories,
    IntercompanyBooks books,
    IntercompanyPairComparer comparer,
    IntercompanyNettedAmounts netted,
    IntercompanySettingsStore settings,
    IUnitOfWork unitOfWork)
{
    /// <summary>Creates a batch, matching the open documents when asked to.</summary>
    /// <param name="group">The group.</param>
    /// <param name="asOf">The date of the balances.</param>
    /// <param name="autoMatch">Whether the documents are compared.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The batch.</returns>
    public Task<IntercompanyReconciliationBatch> RunAsync(ConsolidationGroup group, DateOnly asOf, bool autoMatch, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(group);
        return RunCoreAsync(group, asOf, autoMatch, cancellationToken);
    }

    private static bool SameKind(Invoice invoice, PassiveInvoice passive) => invoice.IsCreditNote == passive.IsCreditNote;

    private static (PassiveInvoice? Document, string? Kind) FindCounterpart(
        IntercompanyGroupSettings options,
        Invoice document,
        IntercompanyTransactionLink? link,
        IReadOnlyList<PassiveInvoice> candidates,
        HashSet<Guid> used)
    {
        var free = candidates.Where(p => !used.Contains(p.Id)).ToList();
        var exact = free.Find(p => p.Id == link?.MirrorDocumentId)
            ?? free.Find(p => SameKind(document, p) && string.Equals(p.InvoiceNumber, document.InvoiceNumber, StringComparison.Ordinal));
        if (exact is not null)
        {
            return (exact, IntercompanyVocabulary.ExactMatch);
        }

        var near = free.Find(p =>
            SameKind(document, p)
            && string.Equals(p.Currency, document.Currency, StringComparison.OrdinalIgnoreCase)
            && Math.Abs(Math.Abs(document.TotalGross) - Math.Abs(p.TotalAmount)) <= options.AmountTolerance
            && Math.Abs(p.Date.DayNumber - document.Date.DayNumber) <= options.DateToleranceDays);
        return (near, near is null ? null : IntercompanyVocabulary.ToleranceMatch);
    }

    private static IntercompanyReconciliationItem NewItem(IntercompanyReconciliationBatch batch, IntercompanyPartyLink party, Invoice document)
    {
        var item = new IntercompanyReconciliationItem
        {
            BatchId = batch.Id,
            GroupId = batch.GroupId,
            EntityATenantId = party.EntityTenantId,
            EntityBTenantId = party.CounterpartyTenantId,
            ADocumentId = document.Id,
            ADocumentNumber = document.InvoiceNumber,
            ADocumentDate = document.Date,
            ACurrency = document.Currency.ToUpperInvariant(),
            AAmount = Math.Abs(document.TotalGross),
            ATax = Math.Abs(document.TotalTax),
        };
        item.AssignTenant(batch.TenantId);
        return item;
    }

    private async Task<IntercompanyReconciliationBatch> RunCoreAsync(ConsolidationGroup group, DateOnly asOf, bool autoMatch, CancellationToken cancellationToken)
    {
        var options = await settings.ForGroupAsync(group, cancellationToken).ConfigureAwait(false);
        var batch = new IntercompanyReconciliationBatch { GroupId = group.Id, AsOfDate = asOf };
        batch.AssignTenant(group.TenantId);
        batch.EnsureIdentity();
        await repositories.Batches.AddAsync(batch, cancellationToken).ConfigureAwait(false);
        if (autoMatch)
        {
            await MatchAllAsync(group, options, batch, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return batch;
    }

    private async Task MatchAllAsync(ConsolidationGroup group, IntercompanyGroupSettings options, IntercompanyReconciliationBatch batch, CancellationToken cancellationToken)
    {
        var parties = await repositories.PartyLinks.ListAsync(p => p.GroupId == group.Id, cancellationToken).ConfigureAwait(false);
        var used = new HashSet<Guid>();
        foreach (var party in parties.Where(p => string.Equals(p.Role, IntercompanyVocabulary.Customer, StringComparison.Ordinal)).OrderBy(p => p.CreatedAt).ThenBy(p => p.Id))
        {
            var supplier = parties.FirstOrDefault(p => string.Equals(p.Role, IntercompanyVocabulary.Supplier, StringComparison.Ordinal) && p.EntityTenantId == party.CounterpartyTenantId && p.CounterpartyTenantId == party.EntityTenantId);
            var candidates = supplier is null
                ? []
                : await books.ReceivedAsync(party.CounterpartyTenantId, supplier.ContactId, batch.AsOfDate, cancellationToken).ConfigureAwait(false);
            await MatchPartyAsync(group, options, batch, party, candidates, used, cancellationToken).ConfigureAwait(false);
            foreach (var passive in candidates.Where(p => !used.Contains(p.Id) && !string.Equals(IntercompanyDocumentSides.SettlementOf(p), IntercompanyVocabulary.Paid, StringComparison.Ordinal)))
            {
                await AddOrphanAsync(batch, party, passive, cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private async Task MatchPartyAsync(
        ConsolidationGroup group,
        IntercompanyGroupSettings options,
        IntercompanyReconciliationBatch batch,
        IntercompanyPartyLink party,
        IReadOnlyList<PassiveInvoice> candidates,
        HashSet<Guid> used,
        CancellationToken cancellationToken)
    {
        var documents = await books.IssuedAsync(party.EntityTenantId, party.ContactId, batch.AsOfDate, cancellationToken).ConfigureAwait(false);
        var ids = documents.Select(d => d.Id).ToArray();
        var links = ids.Length == 0
            ? []
            : await repositories.Links.ListAsync(l => l.GroupId == group.Id && ids.Contains(l.SourceDocumentId), cancellationToken).ConfigureAwait(false);
        var offsets = await netted.ForLinksAsync([.. links.Select(l => l.Id)], cancellationToken).ConfigureAwait(false);
        foreach (var document in documents)
        {
            var link = links.FirstOrDefault(l => l.SourceDocumentId == document.Id && l.MirrorDocumentId is not null);
            var offset = link is null ? 0m : offsets.GetValueOrDefault(link.Id);
            if (string.Equals(IntercompanyDocumentSides.SettlementOf(document, offset), IntercompanyVocabulary.Paid, StringComparison.Ordinal))
            {
                continue;
            }

            var (counterpart, kind) = FindCounterpart(options, document, link, candidates, used);
            var item = NewItem(batch, party, document);
            if (counterpart is not null)
            {
                _ = used.Add(counterpart.Id);
                IntercompanyPairComparer.Fill(item, counterpart);
            }

            await comparer.ApplyAsync(group, options, item, (document, offset, counterpart), batch.AsOfDate, cancellationToken).ConfigureAwait(false);
            var clean = string.Equals(item.AnomalyType, IntercompanyVocabulary.NoAnomaly, StringComparison.Ordinal);
            item.Status = clean ? IntercompanyVocabulary.Matched : IntercompanyVocabulary.Unmatched;
            item.MatchKind = clean ? kind : null;
            await repositories.Items.AddAsync(item, cancellationToken).ConfigureAwait(false);
        }
    }

    private Task AddOrphanAsync(IntercompanyReconciliationBatch batch, IntercompanyPartyLink party, PassiveInvoice passive, CancellationToken cancellationToken)
    {
        var item = new IntercompanyReconciliationItem
        {
            BatchId = batch.Id,
            GroupId = batch.GroupId,
            EntityATenantId = party.EntityTenantId,
            EntityBTenantId = party.CounterpartyTenantId,
            AnomalyType = IntercompanyVocabulary.MissingCounterpartAnomaly,
            AnomalyReason = "missing_in_issuer",
        };
        item.AssignTenant(batch.TenantId);
        IntercompanyPairComparer.Fill(item, passive);
        item.Difference = -item.BAmount!.Value;
        return repositories.Items.AddAsync(item, cancellationToken);
    }
}
