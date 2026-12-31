// <copyright file="ListExportSchedulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DataExport;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DataExport;

/// <summary>Lists the recurring exports, oldest first.</summary>
/// <param name="schedules">The schedules.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListExportSchedulesQueryHandler(IRepository<DataExportSchedule> schedules, IMapper mapper)
    : IRequestHandler<ListExportSchedulesQuery, IReadOnlyList<DataExportScheduleDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<DataExportScheduleDto>> Handle(ListExportSchedulesQuery request, CancellationToken cancellationToken)
    {
        var rows = await schedules.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(s => s.CreatedAt).ThenBy(s => s.Id).Select(mapper.Map<DataExportScheduleDto>)];
    }
}
