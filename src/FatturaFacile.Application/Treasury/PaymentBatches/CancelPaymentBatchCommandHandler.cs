// <copyright file="CancelPaymentBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Handles <see cref="CancelPaymentBatchCommand"/> (Laravel "PaymentFactoryService::cancelBatch"): a batch the bank has not executed ends
/// rejected and its payments are cancelled, which frees their supplier invoices.
/// </summary>
/// <param name="batches">The batches.</param>
/// <param name="lines">The payments.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelPaymentBatchCommandHandler(IRepository<PaymentBatch> batches, IRepository<PaymentLine> lines, IUnitOfWork unitOfWork)
    : IRequestHandler<CancelPaymentBatchCommand, PaymentBatchDto>
{
    /// <inheritdoc/>
    public Task<PaymentBatchDto> Handle(CancelPaymentBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentBatchDto> HandleCoreAsync(CancelPaymentBatchCommand command, CancellationToken cancellationToken)
    {
        var batch = await batches.GetByIdAsync(command.BatchId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.PaymentBatchNotFound();
        if (batch.IsSettled)
        {
            throw TreasuryErrors.BatchSettled();
        }

        var reason = command.Reason.Value ?? CancelPaymentBatchCommand.DefaultReason;
        var payments = await lines.ListAsync(l => l.PaymentBatchId == batch.Id, cancellationToken).ConfigureAwait(false);
        batch.Cancel();
        batches.Update(batch);
        foreach (var line in payments)
        {
            line.Cancel(reason);
            lines.Update(line);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PaymentBatchPresenter.Present(batch, payments);
    }
}
