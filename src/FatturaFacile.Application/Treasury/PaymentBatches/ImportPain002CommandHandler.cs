// <copyright file="ImportPain002CommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// Handles <see cref="ImportPain002Command"/>.
/// </summary>
/// <param name="applier">The status report applier.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ImportPain002CommandHandler(PaymentBatchPain002Applier applier, IUnitOfWork unitOfWork)
    : IRequestHandler<ImportPain002Command, PaymentBatchDto>
{
    /// <inheritdoc/>
    public Task<PaymentBatchDto> Handle(ImportPain002Command request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentBatchDto> HandleCoreAsync(ImportPain002Command command, CancellationToken cancellationToken)
    {
        var result = await applier.ApplyAsync(command.Xml.Value!, command.BatchId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PaymentBatchPresenter.Present(result.Batch, result.Lines);
    }
}
