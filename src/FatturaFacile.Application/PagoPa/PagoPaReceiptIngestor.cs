// <copyright file="PagoPaReceiptIngestor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PagoPa;

/// <summary>
/// Takes in a telematic receipt (RT): stores it once and applies the payment to the debt position, or the installment, that carries
/// its payment identifier, booking the collection on the invoice. A receipt that is sent again is returned as it is and applies
/// nothing a second time; one whose amount does not fit, or for a position that takes no more money, is kept as a discrepancy.
/// </summary>
/// <param name="receipts">The receipts.</param>
/// <param name="positions">The debt positions.</param>
/// <param name="installments">The installments.</param>
/// <param name="poster">The poster of the collections.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PagoPaReceiptIngestor(
    IRepository<PagoPaRtReceipt> receipts,
    IRepository<PagoPaDebtPosition> positions,
    IRepository<PagoPaInstallment> installments,
    PagoPaCollectionPoster poster,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Takes in a receipt and saves.</summary>
    /// <param name="config">The configuration of the creditor.</param>
    /// <param name="payload">The payload.</param>
    /// <param name="format">"xml" or "json"; guessed when <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receipt.</returns>
    public Task<PagoPaIngestedReceipt> IngestAsync(PagoPaIntermediaryConfig config, string payload, string? format, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentNullException.ThrowIfNull(payload);
        return IngestCoreAsync(config, payload, format, cancellationToken);
    }

    private async Task<PagoPaIngestedReceipt> IngestCoreAsync(PagoPaIntermediaryConfig config, string payload, string? format, CancellationToken cancellationToken)
    {
        var data = PagoPaPayloadReader.Receipt(payload, format);
        var configId = config.Id;
        var known = (await receipts.ListAsync(r => r.ConfigId == configId && r.Iuv == data.Iuv && r.Ccp == data.Ccp, cancellationToken).ConfigureAwait(false))
            .FirstOrDefault();
        if (known is not null)
        {
            return new PagoPaIngestedReceipt(known, Created: false);
        }

        var receipt = new PagoPaRtReceipt
        {
            ConfigId = configId,
            Iuv = data.Iuv,
            Ccp = data.Ccp,
            NoticeNumber = data.NoticeNumber,
            PspId = data.PspId,
            PspName = data.PspName,
            PaymentChannel = data.PaymentChannel,
            PaidAmountCents = data.PaidAmountCents,
            FeeCents = data.FeeCents,
            PaymentTimestamp = data.PaymentTimestamp ?? clock.UtcNow,
            RawPayload = payload,
            ReconciliationStatus = ReceiptStatuses.Unmatched,
        };
        var (position, installment) = await FindAsync(configId, data.Iuv, cancellationToken).ConfigureAwait(false);
        if (position is not null)
        {
            receipt.DebtPositionId = position.Id;
            receipt.InstallmentId = installment?.Id;
            receipt.NoticeNumber ??= installment?.NoticeNumber ?? position.NoticeNumber;
            await CollectAsync(receipt, position, installment, cancellationToken).ConfigureAwait(false);
        }

        await receipts.AddAsync(receipt, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new PagoPaIngestedReceipt(receipt, Created: true);
    }

    private async Task CollectAsync(PagoPaRtReceipt receipt, PagoPaDebtPosition position, PagoPaInstallment? installment, CancellationToken cancellationToken)
    {
        var paid = receipt.PaidAmountCents;
        var outstanding = position.AmountCents - position.PaidAmountCents;
        var expected = installment is null ? outstanding : installment.AmountCents - installment.PaidAmountCents;
        if (paid <= 0 || paid > Math.Max(expected, outstanding) || !PagoPaSettlement.CanReceive(position))
        {
            receipt.ReconciliationStatus = ReceiptStatuses.Discrepancy;
            return;
        }

        var posted = await poster.PostAsync(position, paid, receipt.PaymentTimestamp, "PAGOPA-" + receipt.Iuv + "-" + receipt.Ccp, bankLineId: null, cancellationToken).ConfigureAwait(false);
        receipt.PaymentId = posted?.Id.ToString();
        receipt.LedgerEntryId = posted?.JournalEntryId;
        var positionId = position.Id;
        var listed = await installments.ListAsync(i => i.DebtPositionId == positionId, cancellationToken).ConfigureAwait(false);
        var plan = new List<PagoPaInstallment>(listed.Count);
        foreach (var row in listed)
        {
            plan.Add((await installments.GetByIdAsync(row.Id, cancellationToken).ConfigureAwait(false))!);
        }

        PagoPaSettlement.Apply(position, installment, plan, paid);
        receipt.ReconciliationStatus = paid == expected ? ReceiptStatuses.Matched : ReceiptStatuses.Discrepancy;
    }

    private async Task<(PagoPaDebtPosition? Position, PagoPaInstallment? Installment)> FindAsync(Guid configId, string iuv, CancellationToken cancellationToken)
    {
        var direct = (await positions.ListAsync(p => p.ConfigId == configId && p.Iuv == iuv, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (direct is not null)
        {
            return (await positions.GetByIdAsync(direct.Id, cancellationToken).ConfigureAwait(false), null);
        }

        var listed = (await installments.ListAsync(i => i.Iuv == iuv, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (listed is null)
        {
            return (null, null);
        }

        var parent = await positions.GetByIdAsync(listed.DebtPositionId, cancellationToken).ConfigureAwait(false);
        return parent is { IsDeleted: false } && parent.ConfigId == configId
            ? (parent, await installments.GetByIdAsync(listed.Id, cancellationToken).ConfigureAwait(false))
            : (null, null);
    }
}
