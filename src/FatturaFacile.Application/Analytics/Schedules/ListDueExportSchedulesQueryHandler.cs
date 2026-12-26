// <copyright file="ListDueExportSchedulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Analytics;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>Lists the due schedules.</summary>
/// <param name="schedules">The schedules.</param>
/// <param name="time">The clock.</param>
public sealed class ListDueExportSchedulesQueryHandler(IRepository<ExportSchedule> schedules, TimeProvider time)
    : IRequestHandler<ListDueExportSchedulesQuery, IReadOnlyList<Guid>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<Guid>> Handle(ListDueExportSchedulesQuery request, CancellationToken cancellationToken)
    {
        var now = time.GetUtcNow().UtcDateTime;
        var due = await schedules.ListAsync(s => s.IsActive && s.NextRunAt != null && s.NextRunAt <= now, cancellationToken).ConfigureAwait(false);
        return [.. due.Select(s => s.Id)];
    }
}
