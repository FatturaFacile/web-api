// <copyright file="ExpenseCardRelease.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Gives the card statement lines back when the expense lines that used them are removed or their report is cancelled.</summary>
/// <param name="transactions">The card transactions.</param>
/// <param name="lines">The expense lines.</param>
/// <param name="reconciliation">The card reconciliation.</param>
/// <param name="audit">The history of the reports.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ExpenseCardRelease(
    IRepository<ExpenseCardTransaction> transactions,
    IRepository<ExpenseLine> lines,
    ExpenseCardReconciliation reconciliation,
    ExpenseAudit audit,
    IUnitOfWork unitOfWork)
{
    /// <summary>Recomputes the matched amount and the status of card transactions; call it after the lines were saved.</summary>
    /// <param name="transactionIds">The transactions that may have changed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task SyncAsync(IEnumerable<Guid?> transactionIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(transactionIds);
        return SyncCoreAsync(transactionIds, cancellationToken);
    }

    /// <summary>Detaches the card transactions from the lines of a report (the lines keep their payment method) and frees the statement lines.</summary>
    /// <param name="report">The report.</param>
    /// <param name="actorId">The user who cancels the report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ReleaseReportAsync(ExpenseReport report, Guid actorId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(report);
        return ReleaseReportCoreAsync(report, actorId, cancellationToken);
    }

    private async Task SyncCoreAsync(IEnumerable<Guid?> transactionIds, CancellationToken cancellationToken)
    {
        foreach (var id in transactionIds.Where(i => i is not null).Select(i => i!.Value).Distinct())
        {
            if (await transactions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is { } transaction)
            {
                _ = await reconciliation.SyncAsync(transaction, cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private async Task ReleaseReportCoreAsync(ExpenseReport report, Guid actorId, CancellationToken cancellationToken)
    {
        var reportId = report.Id;
        var linked = await lines.ListAsync(l => l.ExpenseReportId == reportId && l.CorporateCardTransactionId != null, cancellationToken).ConfigureAwait(false);
        if (linked.Count == 0)
        {
            return;
        }

        List<Guid?> released = [];
        foreach (var line in linked)
        {
            released.Add(line.CorporateCardTransactionId);
            await audit.WriteAsync(
                report,
                new ExpenseAuditEntry(
                    "card_released",
                    actorId,
                    Payload: new Dictionary<string, object?>(StringComparer.Ordinal) { ["transaction_id"] = line.CorporateCardTransactionId },
                    LineId: line.Id),
                cancellationToken).ConfigureAwait(false);
            line.CorporateCardTransactionId = null;
            lines.Update(line);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await SyncCoreAsync(released, cancellationToken).ConfigureAwait(false);
    }
}
