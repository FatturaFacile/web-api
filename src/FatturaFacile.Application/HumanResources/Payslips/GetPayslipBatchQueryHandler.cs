// <copyright file="GetPayslipBatchQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Payslips;

/// <summary>Handles <see cref="GetPayslipBatchQuery"/>.</summary>
/// <param name="deliveries">The deliveries.</param>
/// <param name="payslips">The payslip access.</param>
public sealed class GetPayslipBatchQueryHandler(IRepository<DocumentDelivery> deliveries, PayslipAccess payslips) : IRequestHandler<GetPayslipBatchQuery, PayslipBatchDto>
{
    /// <inheritdoc/>
    public Task<PayslipBatchDto> Handle(GetPayslipBatchQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayslipBatchDto> HandleCoreAsync(GetPayslipBatchQuery request, CancellationToken cancellationToken)
    {
        await payslips.RequireSensitiveAsync(cancellationToken).ConfigureAwait(false);
        var batch = await payslips.BatchAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var id = batch.Id;
        var documents = await deliveries.ListAsync(x => x.BatchId == id, cancellationToken).ConfigureAwait(false);
        return payslips.View(batch, documents);
    }
}
