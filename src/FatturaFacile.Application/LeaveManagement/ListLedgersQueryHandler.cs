// <copyright file="ListLedgersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Handles <see cref="ListLedgersQuery"/>.</summary>
/// <param name="ledgers">The ledgers.</param>
/// <param name="employees">The employees.</param>
/// <param name="actors">The actors.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListLedgersQueryHandler(IRepository<LmAccrualLedger> ledgers, IRepository<Employee> employees, LmActors actors, IGridQuery gridQuery)
    : IRequestHandler<ListLedgersQuery, GridResult<LmLedgerDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<LmLedgerDto>> Handle(ListLedgersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<LmLedgerDto>> HandleCoreAsync(ListLedgersQuery request, CancellationToken cancellationToken)
    {
        var query = ledgers.Query();
        if (request.FiscalYear is { } year)
        {
            query = query.Where(x => x.FiscalYear == year);
        }

        if (!string.IsNullOrEmpty(request.Country))
        {
            var country = request.Country.ToUpperInvariant();
            query = query.Where(x => x.Country == country);
        }

        if (!string.IsNullOrEmpty(request.LeaveType))
        {
            var leaveType = request.LeaveType;
            query = query.Where(x => x.LeaveType == leaveType);
        }

        if (await actors.IsManagerAsync(cancellationToken).ConfigureAwait(false))
        {
            if (!string.IsNullOrEmpty(request.EmployeeId))
            {
                var parsed = Guid.TryParse(request.EmployeeId, out var employeeId);
                var wanted = parsed ? employeeId : Guid.Empty;
                query = query.Where(x => x.EmployeeId == wanted);
            }
        }
        else
        {
            var me = actors.RequireUserId();
            Guid[] own = [.. (await employees.ListAsync(x => x.UserId == me, cancellationToken).ConfigureAwait(false)).Select(x => x.Id)];
            query = query.Where(x => own.Contains(x.EmployeeId));
        }

        var ordered = query.OrderByDescending(x => x.FiscalYear).ThenBy(x => x.LeaveType).ThenBy(x => x.Id);
        var result = await gridQuery.ExecuteAsync(ordered, LmListing.Ledgers, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        Guid[] ids = [.. (result.Page?.Items ?? []).Select(x => x.EmployeeId).Distinct()];
        var people = (await employees.ListAsync(x => ids.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        return result.Map(x => LmViews.Ledger(x, people.GetValueOrDefault(x.EmployeeId)));
    }
}
