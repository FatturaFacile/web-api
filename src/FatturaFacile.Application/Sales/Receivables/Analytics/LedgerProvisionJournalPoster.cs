// <copyright file="LedgerProvisionJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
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
/// <param name="periods">The fiscal period resolver.</param>
public sealed class LedgerProvisionJournalPoster(LedgerSourcePoster poster, LedgerPostingAccounts accounts, FiscalPeriodResolver periods) : IProvisionJournalPoster
{
    private const string ErrorField = "accounts";

    /// <inheritdoc/>
    public async Task EnsureReadyAsync(DateOnly asOf, CancellationToken cancellationToken)
    {
        try
        {
            _ = await accounts.RequireAsync(PostingAccountRoles.BadDebtExpense, cancellationToken).ConfigureAwait(false);
            _ = await accounts.RequireAsync(PostingAccountRoles.BadDebtProvision, cancellationToken).ConfigureAwait(false);
            _ = await periods.ForDateAsync(asOf, cancellationToken).ConfigureAwait(false);
        }
        catch (RequestValidationException refused)
        {
            throw RequestValidationException.ForField(ErrorField, PostingRefusal.Reason(refused));
        }
    }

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
        var label = string.Create(CultureInfo.InvariantCulture, $"Bad debt provision at {request.AsOf:yyyy-MM-dd} ({(increase ? "increase" : "release")})");
        var debited = increase ? expense.Id : provision.Id;
        var credited = increase ? provision.Id : expense.Id;
        JournalPostingLine[] lines =
        [
            new() { AccountId = debited, DebitAmount = amount, Currency = request.Currency, Description = label },
            new() { AccountId = credited, CreditAmount = amount, Currency = request.Currency, Description = label },
        ];
        var posted = await poster.PostAsync(
            new SourcePosting(JournalTypes.BadDebtProvisionSource, request.PostingId, request.AsOf, label, lines, JournalType: JournalTypes.Adjusting),
            cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }
}
