// <copyright file="PaymentRunExecutor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Pays an authorized run (Laravel "PaymentRunService::execute"): records on every invoice the cash transfer, the cash discount
/// and the credit notes offset, each booking its own ledger entry (see <see cref="PayableSettlementPoster"/>), and closes the items
/// it settles. A manual item is not in the ledger: only its own balance changes.
/// </summary>
/// <param name="lifecycle">The approval workflow.</param>
/// <param name="runItems">The rows of the runs.</param>
/// <param name="offsets">The credit note offsets of the runs.</param>
/// <param name="transfers">The transfers of the runs.</param>
/// <param name="guard">The preventive payment block.</param>
/// <param name="settlement">The payments of the received documents.</param>
/// <param name="bankAccounts">The bank accounts, for the IBAN of the account that pays.</param>
/// <param name="closer">The closing of the items.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the execution of a run.")]
public sealed class PaymentRunExecutor(
    PaymentRunLifecycle lifecycle,
    IRepository<PayablePaymentRunItem> runItems,
    IRepository<PayablePaymentRunOffset> offsets,
    IRepository<PayablePaymentRunTransfer> transfers,
    PaymentRunGuard guard,
    PayableSettlementPoster settlement,
    IRepository<BankAccount> bankAccounts,
    PaymentRunItemCloser closer)
{
    /// <summary>
    /// Executes an authorized run; the changes are saved by the unit of work.
    /// </summary>
    /// <param name="runId">The run.</param>
    /// <param name="actorId">Who executes it.</param>
    /// <param name="moment">When.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The executed run.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">The run is not authorized, an item is held or changed.</exception>
    public async Task<PayablePaymentRun> ExecuteAsync(Guid runId, Guid? actorId, DateTime moment, CancellationToken cancellationToken)
    {
        var run = await lifecycle.FindAsync(runId, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(run.Status, PaymentRunStatuses.Authorized, StringComparison.Ordinal))
        {
            throw PayableErrors.NotAuthorized(run.Status);
        }

        var tracked = await guard.EnsurePayableAsync(run, PayableItemStatuses.Authorized, cancellationToken).ConfigureAwait(false);
        var byId = tracked.ToDictionary(i => i.Id);
        var rows = await runItems.ListAsync(r => r.PaymentRunId == run.Id, cancellationToken).ConfigureAwait(false);
        var runOffsets = await offsets.ListAsync(o => o.PaymentRunId == run.Id, cancellationToken).ConfigureAwait(false);
        var bank = run.BankAccountId is { } bankId
            ? await bankAccounts.GetByIdAsync(bankId, cancellationToken).ConfigureAwait(false)
            : null;
        foreach (var row in rows.Where(r => string.Equals(r.Kind, PayableKinds.Invoice, StringComparison.Ordinal)))
        {
            if (!byId.TryGetValue(row.OpenItemId, out var item))
            {
                continue;
            }

            var debitOffsets = runOffsets.Where(o => o.DebitItemId == row.OpenItemId).ToList();
            if (item.PassiveInvoiceId is not null)
            {
                await settlement.PayInvoiceAsync(item, row, debitOffsets, byId, new PaymentRunStamp(run.ExecutionDate, run.RunNumber, bank?.Iban), cancellationToken).ConfigureAwait(false);
            }
            else
            {
                SettleManual(item, row, debitOffsets, byId);
            }
        }

        await closer.CloseAsync(tracked, run, actorId, cancellationToken).ConfigureAwait(false);
        await MarkTransfersPaidAsync(run, cancellationToken).ConfigureAwait(false);
        run.Execute(actorId, moment);
        return run;
    }

    private static void SettleManual(PayableOpenItem item, PayablePaymentRunItem row, List<PayablePaymentRunOffset> debitOffsets, Dictionary<Guid, PayableOpenItem> byId)
    {
        item.ApplyManualSettlement(row.CashAmount + row.SkontoAmount, row.SkontoAmount);
        foreach (var offset in debitOffsets)
        {
            item.ApplyManualSettlement(offset.Amount, 0m);
            if (byId.TryGetValue(offset.CreditItemId, out var credit))
            {
                credit.ApplyManualSettlement(offset.Amount, 0m);
            }
        }
    }

    private async Task MarkTransfersPaidAsync(PayablePaymentRun run, CancellationToken cancellationToken)
    {
        var pending = await transfers.ListAsync(t => t.PaymentRunId == run.Id && t.Status == PayablePaymentRunTransfer.StatusPending, cancellationToken).ConfigureAwait(false);
        foreach (var listed in pending)
        {
            var transfer = await transfers.GetByIdAsync(listed.Id, cancellationToken).ConfigureAwait(false);
            transfer?.MarkPaid();
        }
    }
}
