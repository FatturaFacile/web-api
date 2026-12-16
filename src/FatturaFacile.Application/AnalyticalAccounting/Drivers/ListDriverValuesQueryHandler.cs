// <copyright file="ListDriverValuesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Drivers;

/// <summary>Handles <see cref="ListDriverValuesQuery"/>.</summary>
/// <param name="drivers">The drivers.</param>
/// <param name="values">The driver values.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListDriverValuesQueryHandler(IRepository<AllocationDriver> drivers, IRepository<DriverValue> values, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListDriverValuesQuery, GridResult<DriverValueDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<DriverValueDto>> Handle(ListDriverValuesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<DriverValueDto>> HandleCoreAsync(ListDriverValuesQuery request, CancellationToken cancellationToken)
    {
        var driver = await drivers.GetByIdAsync(request.DriverId, cancellationToken).ConfigureAwait(false) ?? throw AnalyticalErrors.DriverNotFound();
        var selection = values.Query().Where(v => v.AllocationDriverId == driver.Id);
        if (!string.IsNullOrWhiteSpace(request.PeriodKey))
        {
            selection = selection.Where(v => v.PeriodKey == request.PeriodKey);
        }

        var ordered = selection.OrderBy(v => v.PeriodKey);
        var result = await gridQuery.ExecuteAsync(ordered, DriverValueListing.Columns, request.Grid, source => source, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<DriverValueDto>);
    }
}
