// <copyright file="ExpenseCardPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Builds <see cref="ExpenseCardTransactionDto"/> with the card and the matched expense lines.</summary>
/// <param name="accounts">The cards.</param>
/// <param name="lines">The expense lines.</param>
/// <param name="reports">The expense reports.</param>
public sealed class ExpenseCardPresenter(IRepository<ExpenseCardAccount> accounts, IRepository<ExpenseLine> lines, IRepository<ExpenseReport> reports)
{
    /// <summary>Builds the representation of a statement line.</summary>
    /// <param name="row">The statement line.</param>
    /// <param name="context">The loaded context.</param>
    /// <returns>The view of the statement line.</returns>
    public static ExpenseCardTransactionDto Present(ExpenseCardTransaction row, ExpenseCardContext context)
    {
        ArgumentNullException.ThrowIfNull(row);
        ArgumentNullException.ThrowIfNull(context);
        var account = context.Accounts.GetValueOrDefault(row.CardAccountId);
        return new ExpenseCardTransactionDto
        {
            Id = row.Id,
            CardAccountId = row.CardAccountId,
            MerchantName = row.MerchantName,
            TransactionDate = row.TransactionDate,
            PostingDate = row.PostingDate,
            Amount = row.Amount,
            Currency = row.Currency,
            CardLast4 = account?.CardLast4,
            HolderName = account?.HolderName,
            Status = row.Status,
            MatchedAmount = row.MatchedAmount,
            RemainingAmount = row.Amount - row.MatchedAmount,
            MatchedLines =
            [
                .. context.Lines[row.Id].OrderBy(l => l.ExpenseDate).ThenBy(l => l.Id).Select(l => new ExpenseMatchedLineDto(
                    l.Id,
                    l.ExpenseReportId,
                    context.Reports.GetValueOrDefault(l.ExpenseReportId)?.ReportNumber,
                    l.AmountInBaseCurrency)),
            ],
        };
    }

    /// <summary>Loads what is needed to present statement lines.</summary>
    /// <param name="rows">The statement lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The context.</returns>
    public Task<ExpenseCardContext> LoadAsync(IEnumerable<ExpenseCardTransaction> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return LoadCoreAsync([.. rows], cancellationToken);
    }

    private async Task<ExpenseCardContext> LoadCoreAsync(IReadOnlyList<ExpenseCardTransaction> rows, CancellationToken cancellationToken)
    {
        var accountIds = rows.Select(r => r.CardAccountId).Distinct().ToList();
        var transactionIds = rows.Select(r => r.Id).ToList();
        var cards = await accounts.ListAsync(a => accountIds.Contains(a.Id), cancellationToken).ConfigureAwait(false);
        var matched = await lines.ListAsync(l => l.CorporateCardTransactionId != null && transactionIds.Contains(l.CorporateCardTransactionId.Value), cancellationToken).ConfigureAwait(false);
        var reportIds = matched.Select(l => l.ExpenseReportId).Distinct().ToList();
        var owners = await reports.ListAsync(r => reportIds.Contains(r.Id), cancellationToken).ConfigureAwait(false);
        return new ExpenseCardContext(
            cards.ToDictionary(a => a.Id),
            matched.ToLookup(l => l.CorporateCardTransactionId!.Value),
            owners.ToDictionary(r => r.Id));
    }
}
