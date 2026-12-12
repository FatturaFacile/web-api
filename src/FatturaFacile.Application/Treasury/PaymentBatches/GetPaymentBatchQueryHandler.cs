// <copyright file="GetPaymentBatchQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Handles <see cref="GetPaymentBatchQuery"/>.
/// </summary>
/// <param name="batches">The batches.</param>
/// <param name="lines">The payments.</param>
public sealed class GetPaymentBatchQueryHandler(IRepository<PaymentBatch> batches, IRepository<PaymentLine> lines)
    : IRequestHandler<GetPaymentBatchQuery, PaymentBatchDto>
{
    /// <inheritdoc/>
    public Task<PaymentBatchDto> Handle(GetPaymentBatchQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentBatchDto> HandleCoreAsync(GetPaymentBatchQuery query, CancellationToken cancellationToken)
    {
        var batch = await batches.GetByIdAsync(query.BatchId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.PaymentBatchNotFound();
        var payments = await lines.ListAsync(l => l.PaymentBatchId == batch.Id, cancellationToken).ConfigureAwait(false);
        return PaymentBatchPresenter.Present(batch, payments);
    }
}
