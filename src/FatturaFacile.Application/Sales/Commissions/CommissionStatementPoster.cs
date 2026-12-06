// <copyright file="CommissionStatementPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Purchases.CostRules;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Accrues an approved statement in the ledger (Laravel "SalesCommissionService::post"): the accounts of the settings must
/// belong to the tenant, then <see cref="ICommissionJournalPoster"/> books the entry. The outcome is recorded on the statement
/// (posted, or the reason of the refusal while it keeps waiting); the caller saves it.
/// </summary>
/// <param name="settings">The commission settings of the tenant.</param>
/// <param name="accounts">The chart of accounts lookup.</param>
/// <param name="poster">The ledger poster.</param>
public sealed class CommissionStatementPoster(
    IRepository<SalesCommissionSetting> settings,
    IChartAccountLookup accounts,
    ICommissionJournalPoster poster)
{
    /// <summary>
    /// The refusal of accounts that do not exist for the tenant.
    /// </summary>
    public const string ForeignAccountsReason = "Commission posting refused: the accounts do not belong to this company.";

    /// <summary>
    /// Tries to accrue the statement in the ledger and records the outcome on it.
    /// </summary>
    /// <param name="statement">The approved statement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reason the ledger refused the accrual, or <see langword="null"/> when the statement is posted.</returns>
    public Task<string?> TryPostAsync(SalesCommissionStatement statement, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(statement);
        return PostCoreAsync(statement, cancellationToken);
    }

    private async Task<string?> PostCoreAsync(SalesCommissionStatement statement, CancellationToken cancellationToken)
    {
        var setting = (await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var expense = setting?.ExpenseAccountId;
        var payable = setting?.PayableAccountId;
        if (expense is { } expenseId && payable is { } payableId && !await AccountsExistAsync(expenseId, payableId, cancellationToken).ConfigureAwait(false))
        {
            statement.RecordLedgerError(ForeignAccountsReason);
            return ForeignAccountsReason;
        }

        var request = new CommissionJournalRequest(statement.Id, statement.PeriodEnd, statement.PeriodStart, statement.Currency, statement.TotalCommission, expense, payable);
        var result = await poster.PostAsync(request, cancellationToken).ConfigureAwait(false);
        if (result.RefusalReason is { } reason)
        {
            statement.RecordLedgerError(reason);
            return reason;
        }

        statement.MarkPosted(result.JournalEntryId);
        return null;
    }

    private async Task<bool> AccountsExistAsync(Guid expense, Guid payable, CancellationToken cancellationToken) =>
        await accounts.ExistsAsync(expense, cancellationToken).ConfigureAwait(false)
        && await accounts.ExistsAsync(payable, cancellationToken).ConfigureAwait(false);
}
