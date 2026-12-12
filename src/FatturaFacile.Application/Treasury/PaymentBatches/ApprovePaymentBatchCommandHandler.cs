// <copyright file="ApprovePaymentBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Handles <see cref="ApprovePaymentBatchCommand"/> (Laravel "PaymentFactoryService::approveBatch"): the batch must wait for the approval
/// and be approved by someone other than the person who prepared it.
/// </summary>
/// <param name="batches">The batches.</param>
/// <param name="lines">The payments.</param>
/// <param name="approver">The approval flow.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="client">The client of the request.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApprovePaymentBatchCommandHandler(
    IRepository<PaymentBatch> batches,
    IRepository<PaymentLine> lines,
    PaymentBatchApprover approver,
    ICurrentUserService currentUser,
    IClientInfo client,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ApprovePaymentBatchCommand, PaymentBatchDto>
{
    /// <inheritdoc/>
    public Task<PaymentBatchDto> Handle(ApprovePaymentBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentBatchDto> HandleCoreAsync(ApprovePaymentBatchCommand command, CancellationToken cancellationToken)
    {
        var user = currentUser.UserId ?? throw new ForbiddenAccessException();
        var batch = await batches.GetByIdAsync(command.BatchId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.PaymentBatchNotFound();
        await approver.ApproveAsync(batch, user, client.IpAddress, cancellationToken).ConfigureAwait(false);
        batches.Update(batch);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var payments = await lines.ListAsync(l => l.PaymentBatchId == batch.Id, cancellationToken).ConfigureAwait(false);
        return PaymentBatchPresenter.Present(batch, payments);
    }
}
