// <copyright file="RecordCollectionFailureCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Dunning;

/// <summary>
/// Handles <see cref="RecordCollectionFailureCommand"/> (Laravel "DunningService::recordCollectionFailure").
/// </summary>
/// <param name="loader">The subscription loader.</param>
/// <param name="cases">The dunning cases.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordCollectionFailureCommandHandler(SubscriptionLoader loader, DunningCases cases, IUnitOfWork unitOfWork)
    : IRequestHandler<RecordCollectionFailureCommand, DunningRecordDto>
{
    /// <inheritdoc/>
    public Task<DunningRecordDto> Handle(RecordCollectionFailureCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DunningRecordDto> HandleCoreAsync(RecordCollectionFailureCommand command, CancellationToken cancellationToken)
    {
        var context = await loader.LoadAsync(command.SubscriptionId, cancellationToken).ConfigureAwait(false);
        var record = await cases.RecordCollectionFailureAsync(context, command.InvoiceId.Value!.Value, command.Reason.Value, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return DunningRecordDto.From(record);
    }
}
