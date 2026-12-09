// <copyright file="BadDebtProvisionPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Adjusts the booked bad debt provision to the one the open receivables require (Laravel
/// "BadDebtProvisionPostingService"): the difference with what the earlier postings of the currency booked is recorded in a
/// new posting and handed to the ledger. Nothing is recorded when the difference is zero.
/// </summary>
/// <param name="provisions">The provision reader.</param>
/// <param name="postings">The provision postings.</param>
/// <param name="journal">The ledger.</param>
public sealed class BadDebtProvisionPoster(
    BadDebtProvisionReader provisions,
    IRepository<ReceivableProvisionPosting> postings,
    IProvisionJournalPoster journal)
{
    private static readonly JsonSerializerOptions BreakdownOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>
    /// Records the adjustment of the provision as of a day. The posting is added to the unit of work; the caller saves it.
    /// </summary>
    /// <param name="asOf">The day the provision is calculated on.</param>
    /// <param name="currency">The currency; the default currency of the tenant when <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures and the posting, if any.</returns>
    public async Task<ProvisionPostOutcome> PostAsync(DateOnly asOf, string? currency, CancellationToken cancellationToken)
    {
        var calculation = await provisions.CalculateAsync(asOf, customerId: null, currency, cancellationToken).ConfigureAwait(false);
        await journal.EnsureReadyAsync(asOf, cancellationToken).ConfigureAwait(false);
        var booked = await postings.ListAsync(p => p.Currency == calculation.Currency, cancellationToken).ConfigureAwait(false);
        var previous = ReceivablesMath.Round(booked.Sum(p => p.AdjustmentAmount));
        var total = calculation.TotalProvision;
        var adjustment = ReceivablesMath.Round(total - previous);
        if (adjustment == 0m)
        {
            return new ProvisionPostOutcome(total, previous, adjustment, Posting: null);
        }

        var posting = new ReceivableProvisionPosting(asOf, calculation.Currency, total, previous);
        posting.SetBreakdown(JsonSerializer.Serialize(calculation.Lines, BreakdownOptions));
        await postings.AddAsync(posting, cancellationToken).ConfigureAwait(false);
        var entryId = await journal.PostAsync(new ProvisionJournalRequest(posting.Id, asOf, calculation.Currency, adjustment), cancellationToken).ConfigureAwait(false);
        posting.LinkJournalEntry(entryId);
        return new ProvisionPostOutcome(total, previous, adjustment, posting);
    }
}
