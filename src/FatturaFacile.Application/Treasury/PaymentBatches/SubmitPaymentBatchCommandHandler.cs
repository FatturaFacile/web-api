// <copyright file="SubmitPaymentBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Handles <see cref="SubmitPaymentBatchCommand"/> (Laravel "PaymentFactoryService::submitForApproval"): a draft whose supplier invoices are
/// still cleared for payment waits for the approval.
/// </summary>
/// <param name="batches">The batches.</param>
/// <param name="lines">The payments.</param>
/// <param name="factory">The payment batch factory.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SubmitPaymentBatchCommandHandler(
    IRepository<PaymentBatch> batches,
    IRepository<PaymentLine> lines,
    PaymentBatchFactory factory,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SubmitPaymentBatchCommand, PaymentBatchDto>
{
    /// <inheritdoc/>
    public Task<PaymentBatchDto> Handle(SubmitPaymentBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentBatchDto> HandleCoreAsync(SubmitPaymentBatchCommand command, CancellationToken cancellationToken)
    {
        var batch = await batches.GetByIdAsync(command.BatchId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.PaymentBatchNotFound();
        var payments = await lines.ListAsync(l => l.PaymentBatchId == batch.Id, cancellationToken).ConfigureAwait(false);
        if (!batch.IsIn(PaymentBatchStatuses.Draft))
        {
            throw TreasuryErrors.BatchNotDraft(batch.BatchReference);
        }

        await factory.AssertInvoicesClearedAsync(payments.Where(l => l.InvoiceId is not null).Select(l => l.InvoiceId!.Value), cancellationToken).ConfigureAwait(false);
        PaymentBatchApprover.Submit(batch);
        batches.Update(batch);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PaymentBatchPresenter.Present(batch, payments);
    }
}
