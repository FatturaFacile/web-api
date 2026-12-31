// <copyright file="ListDueSnapshotsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.BusinessIntelligence;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Handles <see cref="ListDueSnapshotsQuery"/>.</summary>
/// <param name="queries">The saved queries.</param>
/// <param name="calendar">The calendar of the company.</param>
public sealed class ListDueSnapshotsQueryHandler(IRepository<BiSavedQuery> queries, ITenantCalendar calendar)
    : IRequestHandler<ListDueSnapshotsQuery, IReadOnlyList<Guid>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<Guid>> Handle(ListDueSnapshotsQuery request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var due = await queries
            .ListAsync(q => q.SnapshotFrequency != null && q.NextSnapshotOn != null && q.NextSnapshotOn <= today, cancellationToken)
            .ConfigureAwait(false);
        return [.. due.Select(q => q.Id)];
    }
}
