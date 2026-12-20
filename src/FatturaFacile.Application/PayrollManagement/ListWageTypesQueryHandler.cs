// <copyright file="ListWageTypesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="ListWageTypesQuery"/>.</summary>
/// <param name="wageTypes">The wage types.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListWageTypesQueryHandler(IRepository<PayrollWageTypeRecord> wageTypes, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListWageTypesQuery, GridResult<PayrollWageTypeDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PayrollWageTypeDto>> Handle(ListWageTypesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PayrollWageTypeDto>> HandleCoreAsync(ListWageTypesQuery request, CancellationToken cancellationToken)
    {
        var ordered = wageTypes.Query().OrderBy(w => w.SortOrder).ThenBy(w => w.Code);
        var result = await gridQuery.ExecuteAsync(ordered, PayrollListing.WageTypes, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<PayrollWageTypeDto>);
    }
}
