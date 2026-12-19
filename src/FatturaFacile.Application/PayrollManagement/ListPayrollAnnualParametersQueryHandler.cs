// <copyright file="ListPayrollAnnualParametersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="ListPayrollAnnualParametersQuery"/>.</summary>
/// <param name="parameters">The annual parameters.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPayrollAnnualParametersQueryHandler(IRepository<PayrollAnnualParameter> parameters, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListPayrollAnnualParametersQuery, GridResult<PayrollAnnualParameterDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PayrollAnnualParameterDto>> Handle(ListPayrollAnnualParametersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PayrollAnnualParameterDto>> HandleCoreAsync(ListPayrollAnnualParametersQuery request, CancellationToken cancellationToken)
    {
        var query = parameters.Query().OrderByDescending(p => p.Year).ThenBy(p => p.Country);
        var result = await gridQuery.ExecuteAsync(query, PayrollListing.AnnualParameters, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<PayrollAnnualParameterDto>);
    }
}
