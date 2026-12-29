// <copyright file="ReverseFeePaymentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Payments;

/// <summary>Handles <see cref="ReverseFeePaymentCommand"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="payments">The payments.</param>
/// <param name="instalments">The instalments.</param>
/// <param name="receipts">The receipts.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="timeProvider">The time provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="bridge">The accounting of the payment.</param>
public sealed class ReverseFeePaymentCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationFeePayment> payments,
    IRepository<AssociationFeeInstalment> instalments,
    IRepository<AssociationReceipt> receipts,
    ICurrentUserService currentUser,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork,
    AssociationFeeLedgerBridge bridge)
    : IRequestHandler<ReverseFeePaymentCommand, FeePaymentDto>
{
    /// <inheritdoc/>
    public Task<FeePaymentDto> Handle(ReverseFeePaymentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FeePaymentDto> HandleCoreAsync(ReverseFeePaymentCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireFinanceAsync(cancellationToken).ConfigureAwait(false);
        var payment = await payments.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Payment not found.");
        if (payment.ReversedAt is not null)
        {
            throw AssociationErrors.Conflict("associations.payment_already_reversed", "This payment has already been reversed.");
        }

        var instalment = await instalments.GetByIdAsync(payment.FeeInstalmentId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Fee instalment not found.");
        var receipt = payment.ReceiptId is { } receiptId
            ? await receipts.GetByIdAsync(receiptId, cancellationToken).ConfigureAwait(false)
            : null;
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using var scope = transaction.ConfigureAwait(false);
        if (receipt is not null)
        {
            await bridge.ReverseAsync(payment, receipt.Number, request.ReversedOn ?? DateOnly.FromDateTime(now), cancellationToken).ConfigureAwait(false);
            receipt.CancelledAt = now;
            receipt.CancellationReason = request.Reason;
            receipts.Update(receipt);
        }

        instalment.PaidAmount = Math.Max(0m, instalment.PaidAmount - payment.Amount);
        if (!string.Equals(instalment.Status, AssociationFeeInstalment.CancelledStatus, StringComparison.Ordinal))
        {
            instalment.Status = instalment.PaidAmount > 0m ? AssociationFeeInstalment.PartialStatus : AssociationFeeInstalment.OpenStatus;
        }

        instalments.Update(instalment);
        payment.ReversedAt = now;
        payment.ReversalReason = request.Reason;
        payment.ReversedBy = currentUser.UserId;
        payments.Update(payment);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);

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
