// <copyright file="ListHealthExpensesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HealthExpenses;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>Handles <see cref="ListHealthExpensesQuery"/>.</summary>
/// <param name="expenses">The expenses.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListHealthExpensesQueryHandler(IRepository<HealthExpense> expenses, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListHealthExpensesQuery, GridResult<HealthExpenseDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<HealthExpenseDto>> Handle(ListHealthExpensesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<HealthExpenseDto>> HandleCoreAsync(ListHealthExpensesQuery request, CancellationToken cancellationToken)
    {
        var source = expenses.Query();
        if (request.Year is { } year)
        {
            var first = new DateOnly(year, 1, 1);
            var last = new DateOnly(year, 12, 31);
            source = source.Where(e => e.PaymentDate >= first && e.PaymentDate <= last);
        }

        var ordered = source.OrderByDescending(e => e.PaymentDate).ThenByDescending(e => e.Id);
        var result = await gridQuery.ExecuteAsync(ordered, HealthExpenseListings.Expenses, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<HealthExpenseDto>);
    }
}
