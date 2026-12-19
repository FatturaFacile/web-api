// <copyright file="ListPayrollLegalParametersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="ListPayrollLegalParametersQuery"/>.</summary>
/// <param name="parameters">The legal parameters.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPayrollLegalParametersQueryHandler(IRepository<PayrollLegalParameter> parameters, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListPayrollLegalParametersQuery, GridResult<PayrollLegalParameterDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PayrollLegalParameterDto>> Handle(ListPayrollLegalParametersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PayrollLegalParameterDto>> HandleCoreAsync(ListPayrollLegalParametersQuery request, CancellationToken cancellationToken)
    {
        var ordered = parameters.Query().OrderByDescending(p => p.Year).ThenBy(p => p.Topic);
        var result = await gridQuery.ExecuteAsync(ordered, PayrollListing.LegalParameters, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<PayrollLegalParameterDto>);
    }
}
