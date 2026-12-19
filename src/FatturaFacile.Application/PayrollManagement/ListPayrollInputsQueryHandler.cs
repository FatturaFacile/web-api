// <copyright file="ListPayrollInputsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="ListPayrollInputsQuery"/>.</summary>
/// <param name="inputs">The inputs.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPayrollInputsQueryHandler(IRepository<PayrollTimeInput> inputs, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListPayrollInputsQuery, GridResult<PayrollInputDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PayrollInputDto>> Handle(ListPayrollInputsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PayrollInputDto>> HandleCoreAsync(ListPayrollInputsQuery request, CancellationToken cancellationToken)
    {
        var query = inputs.Query();
        if (request.EmployeeId is { } employeeId)
        {
            query = query.Where(i => i.EmployeeId == employeeId);
        }

        if (request.Year is { } year)
        {
            query = query.Where(i => i.Year == year);
        }

        if (request.Month is { } month)
        {
            query = query.Where(i => i.Month == month);
        }

        var ordered = query.OrderByDescending(i => i.Year).ThenByDescending(i => i.Month).ThenBy(i => i.WageTypeCode);
        var result = await gridQuery.ExecuteAsync(ordered, PayrollListing.Inputs, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<PayrollInputDto>);
    }
}
