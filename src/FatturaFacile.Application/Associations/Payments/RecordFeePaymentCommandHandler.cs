// <copyright file="RecordFeePaymentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Payments;

/// <summary>Handles <see cref="RecordFeePaymentCommand"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="instalments">The instalments.</param>
/// <param name="receipts">The receipts.</param>
/// <param name="recorder">The payment recorder.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordFeePaymentCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationFeeInstalment> instalments,
    IRepository<AssociationReceipt> receipts,
    AssociationFeePaymentRecorder recorder,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RecordFeePaymentCommand, FeePaymentDto>
{
    /// <inheritdoc/>
    public Task<FeePaymentDto> Handle(RecordFeePaymentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FeePaymentDto> HandleCoreAsync(RecordFeePaymentCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireFinanceAsync(cancellationToken).ConfigureAwait(false);
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using var scope = transaction.ConfigureAwait(false);
        var instalment = await instalments.GetByIdAsync(request.InstalmentId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Fee instalment not found.");
        var payment = await recorder.RecordAsync(
            instalment,
            request.Amount!.Value,
            request.PaidOn!.Value,
            request.Method!,
            request.Reference,
            cancellationToken,
            request.ReceiptKind).ConfigureAwait(false);
        instalments.Update(instalment);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);

        var receipt = payment.ReceiptId is { } receiptId
            ? await receipts.GetByIdAsync(receiptId, cancellationToken).ConfigureAwait(false)
            : null;
        return new FeePaymentDto(
            payment.Id,
            payment.FeeInstalmentId,
            payment.MemberId,
            payment.Amount,
            payment.PaidOn,
            payment.Method,
            payment.Reference,
            payment.ReversedAt,
            payment.ReversalReason,
            payment.ReversedBy,
            receipt is null ? null : new FeeReceiptDto(receipt.Id, receipt.Number, receipt.IssuedOn, receipt.Amount, receipt.CancelledAt, receipt.CancellationReason));
    }
}
