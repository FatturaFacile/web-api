// <copyright file="ListTripExpensesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="ListTripExpensesQuery"/>.</summary>
/// <param name="links">The expense links.</param>
/// <param name="expenses">The expenses of the expenses feature.</param>
/// <param name="access">The trip access.</param>
public sealed class ListTripExpensesQueryHandler(IRepository<TravelTripExpense> links, ITravelExpenseSource expenses, TravelTripAccess access)
    : IRequestHandler<ListTripExpensesQuery, IReadOnlyList<TravelLinkedExpenseDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<TravelLinkedExpenseDto>> Handle(ListTripExpensesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static TravelLinkedExpenseDto Present(TravelExpenseInfo expense, string tripCurrency)
    {
        var counted = string.Equals(expense.Status, "approved", StringComparison.Ordinal) && expense.IsReimbursable && string.Equals(expense.Currency, tripCurrency, StringComparison.Ordinal);
        return new TravelLinkedExpenseDto(expense.Id, expense.ExpenseNumber, expense.Date, expense.MerchantName, expense.AmountGross, expense.Currency, expense.Status, counted);
    }

    private async Task<IReadOnlyList<TravelLinkedExpenseDto>> HandleCoreAsync(ListTripExpensesQuery request, CancellationToken cancellationToken)
    {
        var trip = await access.RequireAsync(request.TripId, cancellationToken).ConfigureAwait(false);
        var ids = (await links.ListAsync(l => l.TripId == trip.Id, cancellationToken).ConfigureAwait(false)).Select(l => l.ExpenseId).ToList();
        if (ids.Count == 0)
        {
            return [];
        }

        var found = await expenses.ListAsync(ids, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(e => e.Date).Select(e => Present(e, trip.Currency))];
    }
}
