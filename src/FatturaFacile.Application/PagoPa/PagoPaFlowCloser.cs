// <copyright file="PagoPaFlowCloser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Closes what a clean flow of the settlement settles: the debt positions, the receipts and the payments of the invoices.</summary>
/// <param name="positions">The debt positions.</param>
/// <param name="receipts">The receipts.</param>
/// <param name="payments">The payments of the invoices.</param>
public sealed class PagoPaFlowCloser(
    IRepository<PagoPaDebtPosition> positions,
    IRepository<PagoPaRtReceipt> receipts,
    IRepository<InvoicePayment> payments)
{
    /// <summary>Closes the records of a flow; nothing is saved here.</summary>
    /// <param name="flow">The flow.</param>
    /// <param name="lines">The lines of the flow.</param>
    /// <param name="bankLineId">The bank credit of the flow.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the records are closed.</returns>
    public Task CloseAsync(PagoPaFdrFlow flow, IReadOnlyList<PagoPaFdrFlowItem> lines, Guid bankLineId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(flow);
        ArgumentNullException.ThrowIfNull(lines);
        return CloseCoreAsync(flow, lines, bankLineId, cancellationToken);
    }

    private async Task CloseCoreAsync(PagoPaFdrFlow flow, IReadOnlyList<PagoPaFdrFlowItem> lines, Guid bankLineId, CancellationToken cancellationToken)
    {
        var configId = flow.ConfigId;
        var iuvs = lines.Select(l => l.Iuv).Distinct(StringComparer.Ordinal).ToList();
        foreach (var positionId in lines.Select(l => l.DebtPositionId).OfType<Guid>().Distinct())
        {
            var position = await positions.GetByIdAsync(positionId, cancellationToken).ConfigureAwait(false);
            if (position is { IsDeleted: false } && string.Equals(position.PaymentStatus, PagoPaPaymentStatuses.PaidRt, StringComparison.Ordinal))
            {
                position.PaymentStatus = PagoPaPaymentStatuses.ReconciledFdr;
            }
        }

        var known = await receipts.ListAsync(r => r.ConfigId == configId && iuvs.Contains(r.Iuv), cancellationToken).ConfigureAwait(false);
        foreach (var listed in known)
        {
            if (string.Equals(listed.ReconciliationStatus, ReceiptStatuses.Matched, StringComparison.Ordinal))
            {
                var receipt = await receipts.GetByIdAsync(listed.Id, cancellationToken).ConfigureAwait(false);
                receipt!.ReconciliationStatus = ReceiptStatuses.Reconciled;
            }

            if (Guid.TryParse(listed.PaymentId, out var paymentId)
                && await payments.GetByIdAsync(paymentId, cancellationToken).ConfigureAwait(false) is { BankStatementLineId: null } payment)
            {
                payment.LinkStatementLine(bankLineId);
            }
        }
    }
}
