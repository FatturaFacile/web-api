// <copyright file="TravelLinkedExpenseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Travel;

/// <summary>An expense linked to a trip, with whether it counts in the reconciliation.</summary>
/// <param name="Id">The expense.</param>
/// <param name="ExpenseNumber">The number of the expense.</param>
/// <param name="Date">The day of the expense.</param>
/// <param name="MerchantName">The merchant.</param>
/// <param name="Amount">The gross amount.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Status">The status of the expense.</param>
/// <param name="Counted">True when the expense is approved, reimbursable and in the currency of the trip.</param>
public sealed record TravelLinkedExpenseDto(Guid Id, string ExpenseNumber, DateOnly Date, string? MerchantName, decimal Amount, string Currency, string Status, bool Counted);
