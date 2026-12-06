// <copyright file="ListCommissionStatementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Handles <see cref="ListCommissionStatementsQuery"/> (Laravel "SalesCommissionController::statements"): a manager sees every
/// statement, any other member only the statements of the representative linked to the own account.
/// </summary>
/// <param name="guard">The commission access guard.</param>
/// <param name="statements">The statement repository.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCommissionStatementsQueryHandler(
    CommissionAccessGuard guard,
    IRepository<SalesCommissionStatement> statements,
    IGridQuery gridQuery,
    IMapper mapper)
    : IRequestHandler<ListCommissionStatementsQuery, GridResult<CommissionStatementDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CommissionStatementDto>> Handle(ListCommissionStatementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CommissionStatementDto>> HandleCoreAsync(ListCommissionStatementsQuery request, CancellationToken cancellationToken)
    {
        var query = statements.Query();
        if (!await guard.IsManagerAsync(cancellationToken).ConfigureAwait(false))
        {
            var own = (await guard.FindOwnRepresentativeAsync(cancellationToken).ConfigureAwait(false))?.Id ?? Guid.Empty;
            query = query.Where(s => s.SalesRepresentativeId == own);
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status.Trim();
            query = query.Where(s => s.Status == status);
        }

        if (request.SalesRepresentativeId is { } representativeId)
        {
            query = query.Where(s => s.SalesRepresentativeId == representativeId);
        }

        return await gridQuery.ExecuteAsync(
            query.OrderByDescending(s => s.PeriodStart).ThenBy(s => s.Id),
            CommissionStatementListing.Columns,
            request.Grid,
            rows => rows.ProjectTo<CommissionStatementDto>(mapper.ConfigurationProvider),
            cancellationToken).ConfigureAwait(false);
    }
}
