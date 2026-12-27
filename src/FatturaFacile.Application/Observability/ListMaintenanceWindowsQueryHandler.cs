// <copyright file="ListMaintenanceWindowsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="ListMaintenanceWindowsQuery"/>.</summary>
/// <param name="windows">The windows.</param>
/// <param name="executor">The query executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListMaintenanceWindowsQueryHandler(IRepository<MaintenanceWindow> windows, IQueryExecutor executor, IMapper mapper)
    : IRequestHandler<ListMaintenanceWindowsQuery, IReadOnlyList<MaintenanceWindowDto>>
{
    private const int Limit = 100;

    /// <inheritdoc/>
    public async Task<IReadOnlyList<MaintenanceWindowDto>> Handle(ListMaintenanceWindowsQuery request, CancellationToken cancellationToken)
    {
        var rows = await executor.ToListAsync(windows.Query().OrderByDescending(w => w.StartsAt).Take(Limit), cancellationToken).ConfigureAwait(false);
        return mapper.Map<List<MaintenanceWindowDto>>(rows);
    }
}
