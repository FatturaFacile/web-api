// <copyright file="LedgerProvisionJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Books the adjustment of the bad debt provision in the general ledger (Laravel "BadDebtProvisionPostingService"): a positive
/// adjustment debits the bad debt expense account and credits the bad debt provision account, a release does the opposite. Both
/// accounts are the default posting accounts of the tenant. The entry goes through <see cref="LedgerSourcePoster"/>, so it is booked
/// once per provision posting. A missing role account, fiscal period or lock refuses the posting with a 422 error.
/// </summary>
/// <param name="poster">The ledger source poster.</param>
/// <param name="accounts">The default posting accounts.</param>
public sealed class LedgerProvisionJournalPoster(LedgerSourcePoster poster, LedgerPostingAccounts accounts) : IProvisionJournalPoster
{
    /// <inheritdoc/>
    public Task<Guid?> PostAsync(ProvisionJournalRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return PostCoreAsync(request, cancellationToken);
    }

    private async Task<Guid?> PostCoreAsync(ProvisionJournalRequest request, CancellationToken cancellationToken)
    {
        var expense = await accounts.RequireAsync(PostingAccountRoles.BadDebtExpense, cancellationToken).ConfigureAwait(false);
        var provision = await accounts.RequireAsync(PostingAccountRoles.BadDebtProvision, cancellationToken).ConfigureAwait(false);
        var amount = Math.Abs(request.AdjustmentAmount);
        var increase = request.AdjustmentAmount > 0m;
        var label = string.Create(CultureInfo.InvariantCulture, $"Bad debt provision as of {request.AsOf:yyyy-MM-dd}");
        JournalPostingLine[] lines =
        [
            new() { AccountId = expense.Id, DebitAmount = increase ? amount : 0m, CreditAmount = increase ? 0m : amount, Currency = request.Currency, Description = label },
            new() { AccountId = provision.Id, DebitAmount = increase ? 0m : amount, CreditAmount = increase ? amount : 0m, Currency = request.Currency, Description = label },
        ];
        var posted = await poster.PostAsync(
            new SourcePosting(JournalTypes.BadDebtProvisionSource, request.PostingId, request.AsOf, label, lines),
            cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }
}
