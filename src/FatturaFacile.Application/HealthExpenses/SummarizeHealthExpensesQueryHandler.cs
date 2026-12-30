// <copyright file="SummarizeHealthExpensesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HealthExpenses;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>Handles <see cref="SummarizeHealthExpensesQuery"/>. The amounts are added in memory, in exact cents.</summary>
/// <param name="expenses">The expenses.</param>
public sealed class SummarizeHealthExpensesQueryHandler(IRepository<HealthExpense> expenses)
    : IRequestHandler<SummarizeHealthExpensesQuery, HealthExpenseSummaryDto>
{
    /// <inheritdoc/>
    public Task<HealthExpenseSummaryDto> Handle(SummarizeHealthExpensesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<HealthExpenseSummaryDto> HandleCoreAsync(SummarizeHealthExpensesQuery request, CancellationToken cancellationToken)
    {
        var year = request.Year!.Value;
        var first = new DateOnly(year, 1, 1);
        var last = new DateOnly(year, 12, 31);
        var rows = await expenses.ListAsync(e => e.PaymentDate >= first && e.PaymentDate <= last, cancellationToken).ConfigureAwait(false);
        return new HealthExpenseSummaryDto
        {
            Year = year,
            Count = rows.Count,
            TotalAmount = rows.Sum(e => e.Amount),
            TotalTraceableAmount = rows.Where(e => e.PaymentTraceable).Sum(e => e.Amount),
            OpposedCount = rows.Count(e => e.PatientOpposition),
            ByExpenseType =
            [
                .. rows.GroupBy(e => e.ExpenseType, StringComparer.Ordinal)
                    .OrderBy(g => g.Key, StringComparer.Ordinal)
                    .Select(g => new HealthExpenseTypeTotalDto(g.Key, g.Count(), g.Sum(e => e.Amount))),
            ],
        };
    }
}
