// <copyright file="LinkTripExpenseCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Travel;

/// <summary>
/// Links an expense of the company to a trip. The expense must be the employee's own, reimbursable, not rejected, in the currency
/// of the trip, dated from two weeks before the departure to two months after the return, and not linked to another trip.
/// </summary>
/// <param name="TripId">The trip.</param>
/// <param name="ExpenseId">The expense.</param>
public sealed record LinkTripExpenseCommand(Guid TripId, Guid? ExpenseId) : ICommand<TravelExpenseLinkDto>, ITransactionalRequest;
