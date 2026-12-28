// <copyright file="GetHealthExpenseQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.HealthExpenses;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>Handles <see cref="GetHealthExpenseQuery"/>.</summary>
/// <param name="expenses">The expenses.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetHealthExpenseQueryHandler(IRepository<HealthExpense> expenses, IMapper mapper)
    : IRequestHandler<GetHealthExpenseQuery, HealthExpenseDto>
{
    /// <inheritdoc/>
    public Task<HealthExpenseDto> Handle(GetHealthExpenseQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<HealthExpenseDto> HandleCoreAsync(GetHealthExpenseQuery request, CancellationToken cancellationToken)
    {
        var expense = await expenses.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw HealthExpenseErrors.ExpenseNotFound();
        return mapper.Map<HealthExpenseDto>(expense);
    }
}
