// <copyright file="ListDriversQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Drivers;

/// <summary>Handles <see cref="ListDriversQuery"/>.</summary>
/// <param name="drivers">The drivers.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListDriversQueryHandler(IRepository<AllocationDriver> drivers, IUnitOfWork unitOfWork, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListDriversQuery, GridResult<DriverDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<DriverDto>> Handle(ListDriversQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<DriverDto>> HandleCoreAsync(ListDriversQuery request, CancellationToken cancellationToken)
    {
        var existing = await drivers.ListAsync(d => SystemDrivers.Codes.Contains(d.Code), cancellationToken).ConfigureAwait(false);
        var missing = SystemDrivers.Missing(existing.Select(d => d.Code).ToHashSet(StringComparer.Ordinal));
        foreach (var driver in missing)
        {
            await drivers.AddAsync(driver, cancellationToken).ConfigureAwait(false);
        }

        if (missing.Count > 0)
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        var selection = drivers.Query().OrderBy(d => d.Code);
        var result = await gridQuery.ExecuteAsync(selection, DriverListing.Columns, request.Grid, source => source, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<DriverDto>);
    }
}
