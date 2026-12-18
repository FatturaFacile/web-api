// <copyright file="ListOwnLeaveBalancesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.HumanResources.Leave;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.SelfService;

/// <summary>Handles <see cref="ListOwnLeaveBalancesQuery"/>.</summary>
/// <param name="own">The own employee.</param>
/// <param name="balances">The balances.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListOwnLeaveBalancesQueryHandler(OwnEmployee own, IRepository<LeaveBalance> balances, IMapper mapper)
    : IRequestHandler<ListOwnLeaveBalancesQuery, IReadOnlyList<LeaveBalanceDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<LeaveBalanceDto>> Handle(ListOwnLeaveBalancesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<LeaveBalanceDto>> HandleCoreAsync(ListOwnLeaveBalancesQuery request, CancellationToken cancellationToken)
    {
        var employee = await own.GetAsync(cancellationToken).ConfigureAwait(false);
        var year = request.Year;
        var found = await balances.ListAsync(x => x.EmployeeId == employee.Id && (year == null || x.FiscalYear == year), cancellationToken).ConfigureAwait(false);
        return [.. found.OrderByDescending(x => x.FiscalYear).Select(x => mapper.Map<LeaveBalanceDto>(x) with { EmployeeName = employee.FullName })];
    }
}
