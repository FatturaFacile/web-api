// <copyright file="TravelExpenseInfo.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Travel;

/// <summary>What travel expense needs to know about an expense of the expenses feature.</summary>
/// <param name="Id">The expense.</param>
/// <param name="UserId">The employee who spent the money.</param>
/// <param name="ExpenseNumber">The number of the expense.</param>
/// <param name="Date">The day of the expense.</param>
/// <param name="MerchantName">The merchant.</param>
/// <param name="AmountGross">The gross amount.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Status">The status (draft, submitted, approved, rejected, ...).</param>
/// <param name="IsReimbursable">True when the company reimburses the expense.</param>
public sealed record TravelExpenseInfo(
    Guid Id,
    Guid UserId,
    string ExpenseNumber,
    DateOnly Date,
    string? MerchantName,
    decimal AmountGross,
    string Currency,
    string Status,
    bool IsReimbursable);
