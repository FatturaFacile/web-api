// <copyright file="ListLeaveBalancesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Handles <see cref="ListLeaveBalancesQuery"/>.</summary>
/// <param name="balances">The balances.</param>
/// <param name="views">The names of employees and types.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListLeaveBalancesQueryHandler(IRepository<LeaveBalance> balances, LeaveViews views, IGridQuery gridQuery, IMapper mapper) : IRequestHandler<ListLeaveBalancesQuery, GridResult<LeaveBalanceDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<LeaveBalanceDto>> Handle(ListLeaveBalancesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<LeaveBalanceDto>> HandleCoreAsync(ListLeaveBalancesQuery request, CancellationToken cancellationToken)
    {
        var query = balances.Query();
        if (request.EmployeeId is { } employee)
        {
            query = query.Where(x => x.EmployeeId == employee);
        }

        var result = await gridQuery.ExecuteAsync(query.OrderByDescending(x => x.FiscalYear).ThenBy(x => x.Id), LeaveListing.Balances, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var names = await views.EmployeeNamesAsync([.. (result.Page?.Items ?? []).Select(x => x.EmployeeId)], cancellationToken).ConfigureAwait(false);
        return result.Map(x => mapper.Map<LeaveBalanceDto>(x) with { EmployeeName = names.GetValueOrDefault(x.EmployeeId) });
    }
}
