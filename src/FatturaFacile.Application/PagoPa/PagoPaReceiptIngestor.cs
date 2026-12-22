// <copyright file="PagoPaReceiptIngestor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PagoPa;

/// <summary>
/// Takes in a telematic receipt (RT): stores it once and applies the payment to the debt position, or the installment, that carries
/// its payment identifier. A receipt that is sent again is returned as it is and applies nothing a second time.
/// </summary>
/// <param name="receipts">The receipts.</param>
/// <param name="positions">The debt positions.</param>
/// <param name="installments">The installments.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PagoPaReceiptIngestor(
    IRepository<PagoPaRtReceipt> receipts,
    IRepository<PagoPaDebtPosition> positions,
    IRepository<PagoPaInstallment> installments,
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

    private static string Settled(PagoPaDebtPosition position) =>
        position.PaymentStatus is PagoPaPaymentStatuses.ReconciledFdr or PagoPaPaymentStatuses.Refunded
            ? position.PaymentStatus
            : position.PaidAmountCents >= position.AmountCents ? PagoPaPaymentStatuses.PaidRt : PagoPaPaymentStatuses.PartiallyPaid;

    private static void Apply(PagoPaDebtPosition position, PagoPaInstallment? installment, long paid)
    {
        if (installment is not null)
        {
            installment.PaidAmountCents += paid;
            if (installment.PaidAmountCents >= installment.AmountCents)
            {
                installment.Status = PagoPaInstallmentStatuses.Paid;
            }
        }

        position.PaidAmountCents += paid;
        position.PaymentStatus = Settled(position);
    }

    private async Task<PagoPaIngestedReceipt> IngestCoreAsync(PagoPaIntermediaryConfig config, string payload, string? format, CancellationToken cancellationToken)
    {
        var data = PagoPaPayloadReader.Receipt(payload, format);
        var configId = config.Id;
        var known = (await receipts.ListAsync(r => r.ConfigId == configId && r.Iuv == data.Iuv && r.Ccp == data.Ccp && !r.IsDeleted, cancellationToken).ConfigureAwait(false))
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
            Apply(position, installment, data.PaidAmountCents);
            receipt.DebtPositionId = position.Id;
            receipt.InstallmentId = installment?.Id;
            receipt.NoticeNumber ??= installment?.NoticeNumber ?? position.NoticeNumber;
            receipt.ReconciliationStatus = ReceiptStatuses.Matched;
        }

        await receipts.AddAsync(receipt, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new PagoPaIngestedReceipt(receipt, Created: true);
    }

    private async Task<(PagoPaDebtPosition? Position, PagoPaInstallment? Installment)> FindAsync(Guid configId, string iuv, CancellationToken cancellationToken)
    {
        var direct = (await positions.ListAsync(p => p.ConfigId == configId && p.Iuv == iuv && !p.IsDeleted, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (direct is not null)
        {
            return (await positions.GetByIdAsync(direct.Id, cancellationToken).ConfigureAwait(false), null);
        }

        var listed = (await installments.ListAsync(i => i.Iuv == iuv && !i.IsDeleted, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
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
