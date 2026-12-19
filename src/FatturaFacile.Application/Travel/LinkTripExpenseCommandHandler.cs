// <copyright file="LinkTripExpenseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;
using MediatR;

namespace FatturaFacile.Application.Travel;

/// <summary>Handles <see cref="LinkTripExpenseCommand"/>.</summary>
/// <param name="links">The expense links.</param>
/// <param name="expenses">The expenses of the expenses feature.</param>
/// <param name="access">The trip access.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class LinkTripExpenseCommandHandler(IRepository<TravelTripExpense> links, ITravelExpenseSource expenses, TravelTripAccess access, IUnitOfWork unitOfWork)
    : IRequestHandler<LinkTripExpenseCommand, TravelExpenseLinkDto>
{
    /// <summary>The days before the departure an expense can be dated (pre-paid tickets).</summary>
    public const int DaysBeforeDeparture = 14;

    /// <summary>The days after the return an expense can be dated.</summary>
    public const int DaysAfterReturn = 60;

    /// <inheritdoc/>
    public Task<TravelExpenseLinkDto> Handle(LinkTripExpenseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TravelExpenseLinkDto> HandleCoreAsync(LinkTripExpenseCommand request, CancellationToken cancellationToken)
    {
        var trip = await access.RequireWorkingAsync(request.TripId, cancellationToken).ConfigureAwait(false);
        var expenseId = request.ExpenseId!.Value;
        var expense = await expenses.FindAsync(expenseId, cancellationToken).ConfigureAwait(false) ?? throw TravelErrors.ExpenseNotFound();
        await AssertLinkableAsync(trip, expense, cancellationToken).ConfigureAwait(false);

        await links.AddAsync(new TravelTripExpense { TripId = trip.Id, ExpenseId = expense.Id }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new TravelExpenseLinkDto(trip.Id, expense.Id);
    }

    private async Task AssertLinkableAsync(TravelTrip trip, TravelExpenseInfo expense, CancellationToken cancellationToken)
    {
        if (expense.UserId != trip.UserId)
        {
            throw TravelErrors.ExpenseOtherEmployee();
        }

        if (!expense.IsReimbursable)
        {
            throw TravelErrors.ExpenseNotReimbursable();
        }

        if (string.Equals(expense.Status, "rejected", StringComparison.Ordinal))
        {
            throw TravelErrors.ExpenseRejected();
        }

        if (!string.Equals(expense.Currency, trip.Currency, StringComparison.Ordinal))
        {
            throw TravelErrors.ExpenseCurrencyMismatch(expense.Currency, trip.Currency);
        }

        if (expense.Date < trip.StartDate.AddDays(-DaysBeforeDeparture) || expense.Date > trip.EndDate.AddDays(DaysAfterReturn))
        {
            throw TravelErrors.ExpenseDateOutsideTrip();
        }

        if (await links.AnyAsync(l => l.ExpenseId == expense.Id, cancellationToken).ConfigureAwait(false))
        {
            throw TravelErrors.ExpenseAlreadyLinked();
        }
    }
}
