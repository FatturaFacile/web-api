// <copyright file="ProcessSubscriptionIndexationsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Indexation;

/// <summary>
/// Handles <see cref="ProcessSubscriptionIndexationsCommand"/> (Laravel "IndexationService::processDue"); the customer notices are not sent.
/// </summary>
/// <param name="subscriptions">The subscriptions.</param>
/// <param name="loader">The subscription loader.</param>
/// <param name="indexer">The indexation.</param>
/// <param name="calendar">The calendar of the active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ProcessSubscriptionIndexationsCommandHandler(
    IRepository<Subscription> subscriptions,
    SubscriptionLoader loader,
    SubscriptionIndexer indexer,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork) : IRequestHandler<ProcessSubscriptionIndexationsCommand, IndexationProcessResultDto>
{
    /// <inheritdoc/>
    public Task<IndexationProcessResultDto> Handle(ProcessSubscriptionIndexationsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IndexationProcessResultDto> HandleCoreAsync(ProcessSubscriptionIndexationsCommand command, CancellationToken cancellationToken)
    {
        var asOf = command.AsOf.Value ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        string[] statuses = [SubscriptionStatuses.Active, SubscriptionStatuses.PastDue, SubscriptionStatuses.Paused];
        var due = (await subscriptions.ListAsync(
            s => statuses.Contains(s.Status) && s.IndexationType != null && s.NextIndexationDate != null && s.NextIndexationDate <= asOf,
            cancellationToken).ConfigureAwait(false)).OrderBy(s => s.Id).ToList();
        var applied = 0;
        var skipped = new List<IndexationSkippedDto>();
        foreach (var subscription in due)
        {
            var context = await loader.LoadAsync(subscription.Id, cancellationToken).ConfigureAwait(false);
            try
            {
                _ = await indexer.ApplyAsync(context, subscription.NextIndexationDate, cancellationToken).ConfigureAwait(false);
                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                applied++;
            }
            catch (FieldRuleViolationException exception)
            {
                skipped.Add(new IndexationSkippedDto(subscription.Id, exception.Message));
            }
        }

        return new IndexationProcessResultDto(applied, skipped);
    }
}
