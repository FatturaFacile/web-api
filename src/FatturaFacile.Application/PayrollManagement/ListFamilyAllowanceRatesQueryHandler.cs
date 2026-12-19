// <copyright file="ListFamilyAllowanceRatesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="ListFamilyAllowanceRatesQuery"/>.</summary>
/// <param name="rates">The family allowance rates.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListFamilyAllowanceRatesQueryHandler(IRepository<PayrollFamilyAllowanceRate> rates, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListFamilyAllowanceRatesQuery, GridResult<PayrollFamilyAllowanceRateDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PayrollFamilyAllowanceRateDto>> Handle(ListFamilyAllowanceRatesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PayrollFamilyAllowanceRateDto>> HandleCoreAsync(ListFamilyAllowanceRatesQuery request, CancellationToken cancellationToken)
    {
        var ordered = rates.Query().OrderBy(r => r.Canton).ThenByDescending(r => r.ValidFrom);
        var result = await gridQuery.ExecuteAsync(ordered, PayrollListing.FamilyAllowanceRates, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<PayrollFamilyAllowanceRateDto>);
    }
}
