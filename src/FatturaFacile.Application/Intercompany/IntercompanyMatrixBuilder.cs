// <copyright file="IntercompanyMatrixBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Builds the quadrature matrix: for every ordered pair of entities with a customer link, what the first is owed by the
/// second against what the second owes the first, open at the date and in group currency.
/// </summary>
/// <param name="repositories">The reconciliation records.</param>
/// <param name="books">The documents of the entities.</param>
/// <param name="rates">The group currency conversion.</param>
/// <param name="netted">The netted amounts.</param>
/// <param name="settings">The group settings.</param>
/// <param name="scope">The entities of the group.</param>
public sealed class IntercompanyMatrixBuilder(
    IntercompanyReconciliationRepositories repositories,
    IntercompanyBooks books,
    IntercompanyGroupRates rates,
    IntercompanyNettedAmounts netted,
    IntercompanySettingsStore settings,
    IntercompanyGroupScope scope)
{
    private static readonly string[] CountedAnomalies =
    [
        IntercompanyVocabulary.TimingAnomaly,
        IntercompanyVocabulary.FxAnomaly,
        IntercompanyVocabulary.AmountAnomaly,
        IntercompanyVocabulary.TaxAnomaly,
        IntercompanyVocabulary.MissingCounterpartAnomaly,
    ];

    /// <summary>Builds the matrix.</summary>
    /// <param name="group">The group.</param>
    /// <param name="asOf">The date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matrix.</returns>
    public Task<IntercompanyMatrixDto> BuildAsync(ConsolidationGroup group, DateOnly asOf, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(group);
        return BuildCoreAsync(group, asOf, cancellationToken);
    }

    private static bool IsOpenBetween(IntercompanyReconciliationItem item, IntercompanyPartyLink party) =>
        item.EntityATenantId == party.EntityTenantId
        && item.EntityBTenantId == party.CounterpartyTenantId
        && !IsClosed(item.Status);

    private static bool IsClosed(string status) =>
        string.Equals(status, IntercompanyVocabulary.WrittenOff, StringComparison.Ordinal)
        || string.Equals(status, IntercompanyVocabulary.Adjusted, StringComparison.Ordinal);

    private async Task<IntercompanyMatrixDto> BuildCoreAsync(ConsolidationGroup group, DateOnly asOf, CancellationToken cancellationToken)
    {
        var options = await settings.ForGroupAsync(group, cancellationToken).ConfigureAwait(false);
        var entities = await scope.EntityIdsAsync(group, cancellationToken).ConfigureAwait(false);
        var names = await scope.NamesAsync([.. entities], cancellationToken).ConfigureAwait(false);
        var batches = await repositories.Batches.ListAsync(b => b.GroupId == group.Id && b.AsOfDate == asOf, cancellationToken).ConfigureAwait(false);
        var latest = batches.OrderByDescending(b => b.CreatedAt).ThenByDescending(b => b.Id).FirstOrDefault();
        var rows = latest is null
            ? []
            : await repositories.Items.ListAsync(i => i.BatchId == latest.Id, cancellationToken).ConfigureAwait(false);
        var parties = await repositories.PartyLinks.ListAsync(p => p.GroupId == group.Id, cancellationToken).ConfigureAwait(false);
        var cells = new List<IntercompanyMatrixCellDto>();
        foreach (var party in parties.Where(p => string.Equals(p.Role, IntercompanyVocabulary.Customer, StringComparison.Ordinal)).OrderBy(p => p.CreatedAt).ThenBy(p => p.Id))
        {
            var (total, openItems) = await ReceivableAsync(group, party, asOf, cancellationToken).ConfigureAwait(false);
            var supplier = parties.FirstOrDefault(p => string.Equals(p.Role, IntercompanyVocabulary.Supplier, StringComparison.Ordinal) && p.EntityTenantId == party.CounterpartyTenantId && p.CounterpartyTenantId == party.EntityTenantId);
            var payable = supplier is null
                ? 0m
                : await PayableAsync(group, party.CounterpartyTenantId, supplier.ContactId, asOf, cancellationToken).ConfigureAwait(false);
            var difference = total - payable;
            var open = rows.Where(r => IsOpenBetween(r, party)).ToList();
            var counts = CountedAnomalies.ToDictionary(
                type => type,
                type => open.Count(r => string.Equals(r.AnomalyType, type, StringComparison.Ordinal)),
                StringComparer.Ordinal);
            var clean = Math.Abs(difference) <= options.AmountTolerance && counts.Values.Sum() == 0;
            cells.Add(new IntercompanyMatrixCellDto
            {
                EntityATenantId = party.EntityTenantId,
                EntityBTenantId = party.CounterpartyTenantId,
                ReceivableA = IntercompanyNumbers.Amount(total),
                PayableB = IntercompanyNumbers.Amount(payable),
                Difference = IntercompanyNumbers.Amount(difference),
                AnomalyCounts = counts,
                Status = clean ? "matched" : "difference",
                OpenItems = openItems,
            });
        }

        return new IntercompanyMatrixDto
        {
            Currency = group.GroupCurrency,
            AsOfDate = asOf,
            Entities = [.. entities.Select(id => new IntercompanyMatrixEntityDto(id, names.GetValueOrDefault(id) ?? id.ToString()))],
            Cells = cells,
        };
    }

    private async Task<(decimal Total, int Count)> ReceivableAsync(ConsolidationGroup group, IntercompanyPartyLink party, DateOnly asOf, CancellationToken cancellationToken)
    {
        var documents = await books.IssuedAsync(party.EntityTenantId, party.ContactId, asOf, cancellationToken).ConfigureAwait(false);
        var ids = documents.Select(d => d.Id).ToArray();
        var links = ids.Length == 0
            ? []
            : await repositories.Links.ListAsync(l => l.GroupId == group.Id && ids.Contains(l.SourceDocumentId), cancellationToken).ConfigureAwait(false);
        var offsets = await netted.ForLinksAsync([.. links.Select(l => l.Id)], cancellationToken).ConfigureAwait(false);
        var total = 0m;
        var count = 0;
        foreach (var document in documents)
        {
            var offset = links.Where(l => l.SourceDocumentId == document.Id).Sum(l => offsets.GetValueOrDefault(l.Id));
            var open = IntercompanyDocumentSides.OpenReceivable(document, offset);
            if (open != 0m)
            {
                count++;
                total += await rates.ConvertAsync(open, document.Currency, group.GroupCurrency, asOf, cancellationToken).ConfigureAwait(false);
            }
        }

        return (total, count);
    }

    private async Task<decimal> PayableAsync(ConsolidationGroup group, Guid tenantId, Guid supplierId, DateOnly asOf, CancellationToken cancellationToken)
    {
        var total = 0m;
        foreach (var document in await books.ReceivedAsync(tenantId, supplierId, asOf, cancellationToken).ConfigureAwait(false))
        {
            var open = IntercompanyDocumentSides.OpenPayable(document);
            if (open != 0m)
            {
                total += await rates.ConvertAsync(open, document.Currency, group.GroupCurrency, asOf, cancellationToken).ConfigureAwait(false);
            }
        }

        return total;
    }
}
