// <copyright file="ApplySubscriptionIndexationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Indexation;

/// <summary>
/// Handles <see cref="ApplySubscriptionIndexationCommand"/> (Laravel "IndexationService::apply"); the customer notice is not sent.
/// </summary>
/// <param name="loader">The subscription loader.</param>
/// <param name="indexer">The indexation.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApplySubscriptionIndexationCommandHandler(SubscriptionLoader loader, SubscriptionIndexer indexer, IUnitOfWork unitOfWork)
    : IRequestHandler<ApplySubscriptionIndexationCommand, IndexationAdjustmentDto>
{
    /// <inheritdoc/>
    public Task<IndexationAdjustmentDto> Handle(ApplySubscriptionIndexationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IndexationAdjustmentDto> HandleCoreAsync(ApplySubscriptionIndexationCommand command, CancellationToken cancellationToken)
    {
        var context = await loader.LoadAsync(command.SubscriptionId, cancellationToken).ConfigureAwait(false);
        var adjustment = await indexer.ApplyAsync(context, command.EffectiveDate.Value, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return IndexationAdjustmentDto.From(adjustment);
    }
}
