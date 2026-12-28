// <copyright file="ListExportSchedulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Analytics;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>Lists the schedules, newest first.</summary>
/// <param name="schedules">The schedules.</param>
/// <param name="access">The access rules.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListExportSchedulesQueryHandler(IRepository<ExportSchedule> schedules, ExportScheduleAccess access, ExportScheduleMapper mapper)
    : IRequestHandler<ListExportSchedulesQuery, IReadOnlyList<ExportScheduleDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<ExportScheduleDto>> Handle(ListExportSchedulesQuery request, CancellationToken cancellationToken)
    {
        var all = await access.IsAdministratorAsync(cancellationToken).ConfigureAwait(false);
        var userId = access.UserId;
        var found = await schedules.ListAsync(s => all || s.UserId == userId, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderByDescending(s => s.Id).Select(mapper.Map)];
    }
}
