// <copyright file="EvaluateDunningReadinessCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Collections;

/// <summary>Level 1 from 10 days overdue, 2 from 30, 3 from 60; a level never goes down.</summary>
/// <param name="collections">The collections.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class EvaluateDunningReadinessCommandHandler(IRepository<ReceivableCollection> collections, ITenantCalendar calendar)
    : IRequestHandler<EvaluateDunningReadinessCommand, DunningReadinessDto>
{
    /// <inheritdoc/>
    public async Task<DunningReadinessDto> Handle(EvaluateDunningReadinessCommand request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var overdue = await collections.ListAsync(
            c => c.Status != ReceivableCollectionStatuses.Collected && c.DueDate < today,
            cancellationToken).ConfigureAwait(false);
        var raised = new List<ReceivableCollectionDto>();
        foreach (var item in overdue.OrderBy(c => c.DueDate).ThenBy(c => c.Id))
        {
            var level = CollectionRules.DunningLevelOf(today.DayNumber - item.DueDate.DayNumber);
            if (level > item.DunningLevel)
            {
                item.DunningLevel = level;
                item.Status = ReceivableCollectionStatuses.Overdue;
                item.AgingBucket = CollectionRules.BucketOf(item.DueDate, today);
                collections.Update(item);
                raised.Add(CollectionRules.Present(item));
            }
        }

        return new DunningReadinessDto(raised.Count, raised);
    }
}
