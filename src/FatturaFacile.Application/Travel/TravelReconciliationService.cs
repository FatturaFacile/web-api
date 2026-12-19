// <copyright file="TravelReconciliationService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Travel;

namespace FatturaFacile.Application.Travel;

/// <summary>
/// Settles a trip: what the company owes the employee (per-diem days, mileage claims and the approved reimbursable expenses
/// linked to the trip) against the advance already paid. A positive balance is owed to the employee, a negative one is owed
/// back by the employee, zero means settled.
/// </summary>
/// <param name="days">The per-diem days.</param>
/// <param name="claims">The mileage claims.</param>
/// <param name="links">The expense links.</param>
/// <param name="expenses">The expenses of the expenses feature.</param>
public sealed class TravelReconciliationService(
    IRepository<TravelPerDiemDay> days,
    IRepository<TravelMileageClaim> claims,
    IRepository<TravelTripExpense> links,
    ITravelExpenseSource expenses)
{
    private const string ApprovedStatus = "approved";
    private const string RejectedStatus = "rejected";

    /// <summary>
    /// The live figures of a trip. Expenses count when they are approved and reimbursable; those still in draft or submitted
    /// block the reconciliation, rejected ones are shown but never counted.
    /// </summary>
    /// <param name="trip">The trip.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The summary.</returns>
    public Task<TravelReconciliationDto> SummarizeAsync(TravelTrip trip, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(trip);
        return SummarizeCoreAsync(trip, cancellationToken);
    }

    private static string DirectionOf(decimal balance) => balance switch
    {
        > 0m => TravelBalanceDirections.OwedToEmployee,
        < 0m => TravelBalanceDirections.OwedByEmployee,
        _ => TravelBalanceDirections.Settled,
    };

    private async Task<TravelReconciliationDto> SummarizeCoreAsync(TravelTrip trip, CancellationToken cancellationToken)
    {
        var tripDays = await days.ListAsync(d => d.TripId == trip.Id, cancellationToken).ConfigureAwait(false);
        var tripClaims = await claims.ListAsync(c => c.TripId == trip.Id, cancellationToken).ConfigureAwait(false);
        var perDiem = tripDays.Sum(d => d.Amount);
        var taxable = tripDays.Sum(d => d.TaxableAmount);
        var mileage = tripClaims.Sum(c => c.Amount);

        var ids = (await links.ListAsync(l => l.TripId == trip.Id, cancellationToken).ConfigureAwait(false)).Select(l => l.ExpenseId).ToList();
        var found = ids.Count == 0 ? [] : await expenses.ListAsync(ids, cancellationToken).ConfigureAwait(false);
        var expenseTotal = 0m;
        var pending = 0;
        var rejected = 0;
        var listed = new List<TravelLinkedExpenseDto>(found.Count);
        foreach (var expense in found.OrderBy(e => e.Date))
        {
            var approved = string.Equals(expense.Status, ApprovedStatus, StringComparison.Ordinal);
            var counted = approved && expense.IsReimbursable && string.Equals(expense.Currency, trip.Currency, StringComparison.Ordinal);
            if (counted)
            {
                expenseTotal += expense.AmountGross;
            }
            else if (string.Equals(expense.Status, RejectedStatus, StringComparison.Ordinal))
            {
                rejected++;
            }
            else if (!approved)
            {
                pending++;
            }

            listed.Add(new TravelLinkedExpenseDto(expense.Id, expense.ExpenseNumber, expense.Date, expense.MerchantName, expense.AmountGross, expense.Currency, expense.Status, counted));
        }

        var totalDue = perDiem + mileage + expenseTotal;
        var advancePaid = trip.AdvancePaidAt is null ? 0m : trip.AdvanceAmount;
        var balance = totalDue - advancePaid;
        return new TravelReconciliationDto
        {
            Currency = trip.Currency,
            PerDiemTotal = perDiem,
            PerDiemTaxableTotal = taxable,
            MileageTotal = mileage,
            ExpensesTotal = expenseTotal,
            TotalDue = totalDue,
            AdvanceAmount = trip.AdvanceAmount,
            AdvancePaid = advancePaid,
            Balance = balance,
            BalanceAmount = Math.Abs(balance),
            Direction = DirectionOf(balance),
            PendingExpenses = pending,
            RejectedExpenses = rejected,
            Expenses = listed,
        };
    }
}
