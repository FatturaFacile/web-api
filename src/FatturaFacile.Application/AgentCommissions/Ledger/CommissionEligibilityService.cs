// <copyright file="CommissionEligibilityService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.AgentCommissions.Ledger;

/// <summary>
/// Works out how much of each commission of an invoice the agent may be paid (Laravel "CommissionAccrualService::refreshEligibility"),
/// from the credit notes, the collections and the bank reconciliations of the invoice, and writes the movements that explain the change.
/// </summary>
/// <param name="entries">The ledger entries.</param>
/// <param name="movements">The movements.</param>
/// <param name="collections">The collections of the invoices.</param>
/// <param name="clock">The clock.</param>
public sealed class CommissionEligibilityService(
    IRepository<CommissionEntry> entries,
    IRepository<EntryMovement> movements,
    InvoiceCollections collections,
    IDateTimeProvider clock)
{
    /// <summary>Re-evaluates every entry of an invoice.</summary>
    /// <param name="invoice">The invoice.</param>
    /// <param name="voided">Whether the invoice is void: every commission is then credited in full.</param>
    /// <param name="created">The entries just accrued and not saved yet.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the entries and the movements are tracked; the caller saves them.</returns>
    public Task RefreshAsync(Invoice invoice, bool voided, IReadOnlyList<CommissionEntry> created, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(created);
        return RefreshCoreAsync(invoice, voided, created, cancellationToken);
    }

    private static string Limit(string text, int length) => text.Length <= length ? text : text[..length];

    private async Task RefreshCoreAsync(Invoice invoice, bool voided, IReadOnlyList<CommissionEntry> created, CancellationToken cancellationToken)
    {
        var invoiceId = invoice.Id;
        var storedIds = (await entries.ListAsync(e => e.InvoiceId == invoiceId, cancellationToken).ConfigureAwait(false))
            .Select(e => e.Id)
            .OrderBy(id => id.ToString(), StringComparer.Ordinal)
            .ToList();
        if (storedIds.Count + created.Count == 0)
        {
            return;
        }

        // The stored entries are loaded tracked, so that the changes below are saved without attaching a second instance of a
        // row the context already tracks (an invoice can be synchronised twice in one request).
        var stored = new List<CommissionEntry>();
        foreach (var id in storedIds)
        {
            if (await entries.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { } tracked)
            {
                stored.Add(tracked);
            }
        }

        var gross = CommissionMath.Round(Math.Max(0m, invoice.TotalGross));
        var credited = voided ? gross : await collections.CreditedGrossAsync(invoice, cancellationToken).ConfigureAwait(false);
        var collected = await collections.PaidAsync(invoiceId, reconciledOnly: false, cancellationToken).ConfigureAwait(false);
        var reconciled = await collections.PaidAsync(invoiceId, reconciledOnly: true, cancellationToken).ConfigureAwait(false);
        var ratios = InvoiceRatios.Of(gross, credited, collected, reconciled);
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var note = Limit("invoice " + invoice.InvoiceNumber, EntryMovement.NoteMaxLength);

        foreach (var entry in stored.Concat(created))
        {
            var result = EntryEligibility.Evaluate(entry, ratios);
            if (result.Delta != 0m)
            {
                var collectedBasis = string.Equals(entry.AccrualBasis, AccrualBases.Collected, StringComparison.Ordinal);
                var first = entry.EligibleAmount == 0m && !collectedBasis && result.Delta >= 0m;

                // A later movement never predates the accrual of the entry, even when the invoice is dated in the future.
                var occurredOn = first || today < entry.AccruedOn ? entry.AccruedOn : today;
                await movements
                    .AddAsync(
                        new EntryMovement(entry.Id, EntryEligibility.MovementKindOf(collectedBasis, result.Delta, voided), CommissionMath.Round(result.Delta), occurredOn, note),
                        cancellationToken)
                    .ConfigureAwait(false);
            }

            entry.ApplyEligibility(
                result.Credited,
                result.Target,
                CommissionMath.Round(ratios.Collected, CommissionMath.RatioScale),
                CommissionMath.Round(ratios.Reconciled, CommissionMath.RatioScale),
                result.Status);
        }
    }
}
