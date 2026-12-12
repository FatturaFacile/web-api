// <copyright file="TreasuryCharge.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Movements;

/// <summary>
/// A bank fee or interest on a bank account.
/// </summary>
/// <param name="BankAccountId">The bank account.</param>
/// <param name="MovementType">The type: bank_fee, interest_income or interest_expense.</param>
/// <param name="Amount">The positive amount.</param>
/// <param name="Date">The day of the movement.</param>
/// <param name="Description">The description, or <see langword="null"/> for the default one.</param>
/// <param name="IdempotencyKey">The client key.</param>
public sealed record TreasuryCharge(Guid BankAccountId, string MovementType, decimal Amount, DateOnly Date, string? Description, string IdempotencyKey);
