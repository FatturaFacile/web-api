// <copyright file="LandedCostJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Application.Procurement.GrIrClosings;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.LandedCosts;

/// <summary>
/// Books the ledger entry of a posted landed cost (Laravel "LandedCostService::post"): the cost leaves the purchase expense
/// account, where the supplier invoice of the freight, duty or insurance booked it, and is capitalised on the goods received, which
/// the ledger carries on the GR/IR clearing account of the company (the stock valuation accounts are not ported). So the entry
/// debits the GR/IR clearing account and credits the purchase expense account, for the amount of the cost, dated the cost date. The
/// entry goes through <see cref="LedgerSourcePoster"/>, so it is booked once per landed cost; a missing account, fiscal period or
/// lock refuses the posting with a 422 error.
/// </summary>
/// <param name="poster">The ledger source poster.</param>
/// <param name="roles">The default posting accounts.</param>
/// <param name="mapping">The GR/IR account mapping of the company.</param>
/// <param name="accounts">The chart of accounts.</param>
/// <param name="context">The tenant of the request.</param>
public sealed class LandedCostJournalPoster(
    LedgerSourcePoster poster,
    LedgerPostingAccounts roles,
    GrIrAccountMappingResolver mapping,
    IRepository<LedgerAccount> accounts,
    FulfilmentContext context) : ILandedCostJournalPoster
{
    /// <inheritdoc/>
    public Task<Guid?> PostAsync(LandedCost cost, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(cost);
        return PostCoreAsync(cost, cancellationToken);
    }

    private async Task<Guid?> PostCoreAsync(LandedCost cost, CancellationToken cancellationToken)
    {
        if (cost.Amount <= 0m)
        {
            return null;
        }

        var expense = await roles.RequireAsync(PostingAccountRoles.PurchaseExpense, cancellationToken).ConfigureAwait(false);
        var tenant = context.TenantId ?? throw new UnauthenticatedException();
        var set = await mapping.ResolveAsync(tenant, cancellationToken).ConfigureAwait(false);
        var code = set.ClearingAccountCode;
        var clearing = (await accounts.ListAsync(a => a.AccountCode == code, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw JournalErrors.Posting($"The GR/IR account [{code}] is not in the chart of accounts of this tenant.");
        var label = $"Landed cost {cost.LandedCostNumber} ({cost.CostType})";
        JournalPostingLine[] lines =
        [
            new() { AccountId = clearing.Id, DebitAmount = cost.Amount, Currency = cost.Currency, Description = label },
            new() { AccountId = expense.Id, CreditAmount = cost.Amount, Currency = cost.Currency, Description = label },
        ];
        var posted = await poster.PostAsync(new SourcePosting(JournalTypes.LandedCostSource, cost.Id, cost.CostDate, label, lines, cost.LandedCostNumber), cancellationToken).ConfigureAwait(false);
        return posted.Entry.Id;
    }
}
