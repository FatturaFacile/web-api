// <copyright file="GetRibaBatchQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// Handles <see cref="GetRibaBatchQuery"/> (Laravel "RibaController::show").
/// </summary>
/// <param name="presentations">The presentations.</param>
/// <param name="receipts">The receipts.</param>
/// <param name="batches">The payment batches.</param>
public sealed class GetRibaBatchQueryHandler(IRepository<RibaPresentation> presentations, IRepository<RibaReceipt> receipts, IRepository<PaymentBatch> batches)
    : IRequestHandler<GetRibaBatchQuery, RibaPresentationDto>
{
    /// <inheritdoc/>
    public Task<RibaPresentationDto> Handle(GetRibaBatchQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.BatchId, cancellationToken);
    }

    private async Task<RibaPresentationDto> HandleCoreAsync(Guid batchId, CancellationToken cancellationToken)
    {
        var presentation = (await presentations.ListAsync(p => p.PaymentBatchId == batchId, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw RibaErrors.BatchNotFound();
        var stored = await receipts.ListAsync(r => r.RibaPresentationId == presentation.Id, cancellationToken).ConfigureAwait(false);
        var batch = await batches.GetByIdAsync(batchId, cancellationToken).ConfigureAwait(false);
        return RibaPresenter.Present(presentation, stored, batch);
    }
}
