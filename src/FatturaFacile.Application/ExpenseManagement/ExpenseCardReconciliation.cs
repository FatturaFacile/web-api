// <copyright file="ExpenseCardReconciliation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Imports corporate card statements and matches their lines to expense lines.</summary>
/// <param name="transactions">The statement lines.</param>
/// <param name="lines">The expense lines.</param>
/// <param name="reports">The expense reports.</param>
/// <param name="assessor">The line assessor.</param>
/// <param name="totals">The report totals.</param>
/// <param name="audit">The report history.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ExpenseCardReconciliation(
    IRepository<ExpenseCardTransaction> transactions,
    IRepository<ExpenseLine> lines,
    IRepository<ExpenseReport> reports,
    ExpenseLineAssessor assessor,
    ExpenseReportTotals totals,
    ExpenseAudit audit,
    IUnitOfWork unitOfWork)
{
    private const decimal CoverageTolerance = 0.01m;

    /// <summary>Imports statement lines; a line whose external identifier is already imported for the card is returned as it is.</summary>
    /// <param name="account">The card.</param>
    /// <param name="rows">The statement lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines, in the order they were sent.</returns>
    public Task<IReadOnlyList<ExpenseCardTransaction>> ImportAsync(ExpenseCardAccount account, IReadOnlyList<ExpenseCardTransactionInput> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(account);
        ArgumentNullException.ThrowIfNull(rows);
        return ImportCoreAsync(account, rows, cancellationToken);
    }

    /// <summary>Matches a statement line to expense lines.</summary>
    /// <param name="transaction">The statement line.</param>
    /// <param name="matches">The expense lines to match.</param>
    /// <param name="userId">Who matches.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statement line after the change.</returns>
    public Task<ExpenseCardTransaction> MatchAsync(ExpenseCardTransaction transaction, IReadOnlyList<ExpenseCardMatchInput> matches, Guid userId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transaction);
        ArgumentNullException.ThrowIfNull(matches);
        return MatchCoreAsync(transaction, matches, userId, cancellationToken);
    }

    /// <summary>Releases the expense lines matched to a statement line.</summary>
    /// <param name="transaction">The statement line.</param>
    /// <param name="userId">Who releases them.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statement line after the change.</returns>
    public Task<ExpenseCardTransaction> UnmatchAsync(ExpenseCardTransaction transaction, Guid userId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transaction);
        return UnmatchCoreAsync(transaction, userId, cancellationToken);
    }

    /// <summary>Marks a statement line that has no expense as ignored or disputed.</summary>
    /// <param name="transaction">The statement line.</param>
    /// <param name="status">The status.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statement line after the change.</returns>
    public Task<ExpenseCardTransaction> MarkAsync(ExpenseCardTransaction transaction, string status, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transaction);
        return MarkCoreAsync(transaction, status, cancellationToken);
    }

    /// <summary>Recomputes the matched amount and the status of a card transaction from the lines that still point to it.</summary>
    /// <param name="transaction">The transaction.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The transaction with its new matched amount and status.</returns>
    public Task<ExpenseCardTransaction> SyncAsync(ExpenseCardTransaction transaction, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transaction);
        return RefreshAsync(transaction, cancellationToken);
    }

    private static decimal AmountOf(IEnumerable<ExpenseLine> matched) => matched.Sum(l => l.AmountInBaseCurrency);

    private static void AssertEditable(ExpenseReport report)
    {
        if (!ExpenseReportStatuses.IsEditable(report.Status))
        {
            throw ExpenseErrors.ReportNotEditable();
        }
    }

    private async Task<IReadOnlyList<ExpenseCardTransaction>> ImportCoreAsync(ExpenseCardAccount account, IReadOnlyList<ExpenseCardTransactionInput> rows, CancellationToken cancellationToken)
    {
        var accountId = account.Id;
        List<ExpenseCardTransaction> imported = [];
        var added = new Dictionary<string, ExpenseCardTransaction>(StringComparer.Ordinal);
        foreach (var row in rows)
        {
            var externalId = string.IsNullOrEmpty(row.ExternalId) ? null : row.ExternalId;
            var existing = externalId is null
                ? null
                : added.GetValueOrDefault(externalId)
                    ?? (await transactions.ListAsync(t => t.CardAccountId == accountId && t.ExternalId == externalId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
            if (existing is null)
            {
                existing = new ExpenseCardTransaction
                {
                    CardAccountId = account.Id,
                    ExternalId = externalId,
                    MerchantName = row.MerchantName!.Trim(),
                    TransactionDate = row.TransactionDate!.Value,
                    PostingDate = row.PostingDate,
                    Amount = ExpenseMoney.Round(row.Amount!.Value),
                    Currency = (row.Currency ?? account.Currency).Trim().ToUpperInvariant(),
                    Status = ExpenseReconciliationStatuses.Unmatched,
                    MatchedAmount = 0m,
                };
                await transactions.AddAsync(existing, cancellationToken).ConfigureAwait(false);
                if (externalId is not null)
                {
                    added[externalId] = existing;
                }
            }

            imported.Add(existing);
        }

        return imported;
    }

    private async Task<ExpenseCardTransaction> MatchCoreAsync(ExpenseCardTransaction transaction, IReadOnlyList<ExpenseCardMatchInput> matches, Guid userId, CancellationToken cancellationToken)
    {
        if (matches.Count == 0)
        {
            throw ExpenseErrors.CardTransactionMismatch();
        }

        if (string.Equals(transaction.Status, ExpenseReconciliationStatuses.Ignored, StringComparison.Ordinal)
            || string.Equals(transaction.Status, ExpenseReconciliationStatuses.Disputed, StringComparison.Ordinal))
        {
            throw ExpenseErrors.InvalidTransition(transaction.Status, ExpenseReconciliationStatuses.Matched);
        }

        var transactionId = transaction.Id;
        var allocated = AmountOf(await lines.ListAsync(l => l.CorporateCardTransactionId == transactionId, cancellationToken).ConfigureAwait(false));
        foreach (var match in matches)
        {
            var line = await lines.GetByIdAsync(match.ExpenseLineId!.Value, cancellationToken).ConfigureAwait(false) ?? throw ExpenseErrors.LineNotFound();
            var report = await reports.GetByIdAsync(line.ExpenseReportId, cancellationToken).ConfigureAwait(false) ?? throw ExpenseErrors.LineNotFound();
            if (line.CorporateCardTransactionId is { } other && other != transaction.Id)
            {
                throw ExpenseErrors.CardTransactionAlreadyMatched();
            }

            if (!string.Equals(report.Currency, transaction.Currency, StringComparison.Ordinal))
            {
                throw ExpenseErrors.CardTransactionMismatch();
            }

            AssertEditable(report);
            if (line.CorporateCardTransactionId != transaction.Id)
            {
                allocated += match.Amount is { } part ? ExpenseMoney.Round(part) : line.AmountInBaseCurrency;
            }

            if (allocated > transaction.Amount)
            {
                throw ExpenseErrors.AmountExceedsTransaction(ExpenseMoney.Text(transaction.Amount));
            }

            line.PaymentMethod = ExpensePaymentMethods.CorporateCard;
            line.CorporateCardTransactionId = transaction.Id;
            line.IsReimbursable = false;
            line.IsTraceablePayment = true;
            await assessor.ReassessAsync(report, line, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await totals.RecalculateAsync(report, cancellationToken).ConfigureAwait(false);
            await audit.WriteAsync(
                report,
                new ExpenseAuditEntry(
                    "card_matched",
                    userId,
                    Payload: new Dictionary<string, object?>(StringComparer.Ordinal) { ["transaction_id"] = transaction.Id },
                    LineId: line.Id),
                cancellationToken).ConfigureAwait(false);
        }

        return await RefreshAsync(transaction, cancellationToken).ConfigureAwait(false);
    }

    private async Task<ExpenseCardTransaction> UnmatchCoreAsync(ExpenseCardTransaction transaction, Guid userId, CancellationToken cancellationToken)
    {
        var transactionId = transaction.Id;
        foreach (var line in await lines.ListAsync(l => l.CorporateCardTransactionId == transactionId, cancellationToken).ConfigureAwait(false))
        {
            var report = await reports.GetByIdAsync(line.ExpenseReportId, cancellationToken).ConfigureAwait(false) ?? throw ExpenseErrors.LineNotFound();
            AssertEditable(report);
            line.PaymentMethod = ExpensePaymentMethods.EmployeeOutOfPocket;
            line.CorporateCardTransactionId = null;
            line.IsReimbursable = true;
            await assessor.ReassessAsync(report, line, cancellationToken).ConfigureAwait(false);

            // The list was read untracked: without the update the statement line would stay linked
            lines.Update(line);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await totals.RecalculateAsync(report, cancellationToken).ConfigureAwait(false);
            await audit.WriteAsync(
                report,
                new ExpenseAuditEntry(
                    "card_unmatched",
                    userId,
                    Payload: new Dictionary<string, object?>(StringComparer.Ordinal) { ["transaction_id"] = transaction.Id },
                    LineId: line.Id),
                cancellationToken).ConfigureAwait(false);
        }

        return await RefreshAsync(transaction, cancellationToken).ConfigureAwait(false);
    }

    private async Task<ExpenseCardTransaction> MarkCoreAsync(ExpenseCardTransaction transaction, string status, CancellationToken cancellationToken)
    {
        var transactionId = transaction.Id;
        if (await lines.AnyAsync(l => l.CorporateCardTransactionId == transactionId, cancellationToken).ConfigureAwait(false))
        {
            throw ExpenseErrors.CardTransactionAlreadyMatched();
        }

        transaction.Status = status;
        transaction.MatchedAmount = 0m;
        return transaction;
    }

    private async Task<ExpenseCardTransaction> RefreshAsync(ExpenseCardTransaction transaction, CancellationToken cancellationToken)
    {
        var transactionId = transaction.Id;
        var matched = AmountOf(await lines.ListAsync(l => l.CorporateCardTransactionId == transactionId, cancellationToken).ConfigureAwait(false));
        var covered = matched > 0m && Math.Abs(transaction.Amount - matched) <= CoverageTolerance;
        transaction.MatchedAmount = matched;
        transaction.Status = covered ? ExpenseReconciliationStatuses.Matched : ExpenseReconciliationStatuses.Unmatched;
        return transaction;
    }
}
