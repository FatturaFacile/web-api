// <copyright file="SddCandidateReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>Finds the receivables that can be collected by direct debit.</summary>
/// <param name="mandates">The mandates.</param>
/// <param name="items">The receivables.</param>
/// <param name="debits">The debits of the batches.</param>
/// <param name="notices">The advance notices.</param>
/// <param name="synchronizer">The receivable synchronizer.</param>
public sealed class SddCandidateReader(
    IRepository<SddMandate> mandates,
    IRepository<ReceivableOpenItem> items,
    IRepository<SddCollectionItem> debits,
    IRepository<SddPreNotification> notices,
    ReceivableItemSynchronizer synchronizer)
{
    private const string Currency = "EUR";

    /// <summary>Whether a notice covers the debit: same mandate, amount and date, given at least the notice days before it.</summary>
    /// <param name="notice">The notice.</param>
    /// <param name="mandate">The mandate.</param>
    /// <param name="item">The receivable.</param>
    /// <param name="date">The collection date.</param>
    /// <returns>True when it covers it.</returns>
    public static bool Covers(SddPreNotification notice, SddMandate mandate, ReceivableOpenItem item, DateOnly date)
    {
        ArgumentNullException.ThrowIfNull(notice);
        ArgumentNullException.ThrowIfNull(mandate);
        ArgumentNullException.ThrowIfNull(item);
        var sameDebit = (notice.MandateId, notice.ReceivableItemId, notice.CollectionDate, notice.Amount) == (mandate.Id, item.Id, date, item.OpenAmount);
        return sameDebit
            && string.Equals(notice.Status, SddNoticeStatuses.Sent, StringComparison.Ordinal)
            && DateOnly.FromDateTime(notice.NotifiedAt).AddDays(mandate.NoticeDays) <= date;
    }

    /// <summary>Whether the mandate can be debited on the date.</summary>
    /// <param name="mandate">The mandate.</param>
    /// <param name="date">The collection date.</param>
    /// <returns>True for an active, still valid mandate that is not a used one-off.</returns>
    public static bool IsCollectable(SddMandate mandate, DateOnly date)
    {
        ArgumentNullException.ThrowIfNull(mandate);
        var used = mandate.CollectionsCount > 0 && string.Equals(mandate.SequenceMode, SddSequenceModes.OneOff, StringComparison.Ordinal);
        var expired = mandate.ValidUntil < date;
        return !used && !expired && string.Equals(mandate.Status, SddMandateStatuses.Active, StringComparison.Ordinal);
    }

    /// <summary>The open receivables due by the date of customers with a collectable mandate of the scheme, not in a batch yet.</summary>
    /// <param name="date">The collection date.</param>
    /// <param name="scheme">CORE or B2B.</param>
    /// <param name="customerId">The customer to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The candidates, oldest due date first.</returns>
    public Task<IReadOnlyList<SddCandidate>> ReadAsync(DateOnly date, string scheme, Guid? customerId, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(scheme);
        return ReadCoreAsync(date, scheme, customerId, cancellationToken);
    }

    private static bool IsOpenStatus(string status) =>
        string.Equals(status, ReceivableStatus.Open.ToWire(), StringComparison.Ordinal)
        || string.Equals(status, ReceivableStatus.PartiallyPaid.ToWire(), StringComparison.Ordinal);

    private static SddCandidate Candidate(ReceivableOpenItem item, SddMandate mandate, List<SddPreNotification> latestFirst, DateOnly date)
    {
        var valid = latestFirst.FirstOrDefault(n => Covers(n, mandate, item, date));
        return new SddCandidate(item, mandate, valid ?? latestFirst.Find(n => n.ReceivableItemId == item.Id), valid is not null);
    }

    private async Task<IReadOnlyList<SddCandidate>> ReadCoreAsync(DateOnly date, string scheme, Guid? customerId, CancellationToken cancellationToken)
    {
        var found = await mandates.ListAsync(
            m => m.Scheme == scheme && m.Status == SddMandateStatuses.Active && (customerId == null || m.CustomerId == customerId),
            cancellationToken).ConfigureAwait(false);
        var byCustomer = found
            .Where(m => IsCollectable(m, date))
            .GroupBy(m => m.CustomerId)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(m => m.SignatureDate).ThenByDescending(m => m.Id).First());
        if (byCustomer.Count == 0)
        {
            return [];
        }

        foreach (var customer in byCustomer.Keys)
        {
            await synchronizer.SyncAsync(customer, cancellationToken).ConfigureAwait(false);
        }

        var customers = byCustomer.Keys.ToList();
        var open = await items.ListAsync(
            i => customers.Contains(i.CustomerId) && i.Currency == Currency && i.DueDate <= date,
            cancellationToken).ConfigureAwait(false);
        var busy = (await debits.ListAsync(d => d.Status == SddCollectionItemStatuses.Pending, cancellationToken).ConfigureAwait(false))
            .Select(d => d.ReceivableItemId)
            .ToHashSet();
        var eligible = open
            .Where(i => i.IsOpen && IsOpenStatus(i.Status) && !busy.Contains(i.Id))
            .OrderBy(i => i.DueDate)
            .ThenBy(i => i.Id)
            .ToList();
        var ids = eligible.ConvertAll(i => i.Id);
        var given = await notices.ListAsync(n => ids.Contains(n.ReceivableItemId), cancellationToken).ConfigureAwait(false);
        var latestFirst = given.OrderByDescending(n => n.NotifiedAt).ToList();
        return [.. eligible.Select(item => Candidate(item, byCustomer[item.CustomerId], latestFirst, date))];
    }
}
