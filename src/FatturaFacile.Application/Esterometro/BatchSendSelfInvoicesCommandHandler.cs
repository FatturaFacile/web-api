// <copyright file="BatchSendSelfInvoicesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Handles <see cref="BatchSendSelfInvoicesCommand"/>: each self-invoice is sent on its own, a failure is reported and the batch goes on.</summary>
/// <param name="invoices">The self-invoices.</param>
/// <param name="dispatcher">The dispatcher.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class BatchSendSelfInvoicesCommandHandler(IRepository<SelfInvoice> invoices, SelfInvoiceDispatcher dispatcher, IUnitOfWork unitOfWork)
    : IRequestHandler<BatchSendSelfInvoicesCommand, BatchSendResultDto>
{
    private const string NotFound = "Not found";

    /// <inheritdoc/>
    public Task<BatchSendResultDto> Handle(BatchSendSelfInvoicesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Ids ?? [], cancellationToken);
    }

    private async Task<BatchSendResultDto> HandleCoreAsync(IReadOnlyList<string> ids, CancellationToken cancellationToken)
    {
        List<Guid> sent = [];
        List<BatchSendFailureDto> failed = [];
        foreach (var requested in ids)
        {
            var invoice = await invoices.GetByIdAsync(Guid.Parse(requested), cancellationToken).ConfigureAwait(false);
            if (invoice is null)
            {
                failed.Add(new BatchSendFailureDto(requested, NotFound));
                continue;
            }

            try
            {
                await dispatcher.DispatchAsync(invoice, cancellationToken).ConfigureAwait(false);
                sent.Add(invoice.Id);
            }
            catch (DomainException failure)
            {
                // What the failed attempt left unsaved must not leak into the next self-invoice of the batch.
                unitOfWork.DiscardChanges();
                failed.Add(new BatchSendFailureDto(requested, failure.Message));
            }
        }

        return new BatchSendResultDto(sent, failed);
    }
}
