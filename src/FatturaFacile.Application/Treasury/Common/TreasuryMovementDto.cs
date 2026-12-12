// <copyright file="TreasuryMovementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Common;

/// <summary>
/// A transfer, bank fee or interest the treasury posted (Laravel "TreasuryBankMovementResource").
/// </summary>
/// <param name="Id">The movement.</param>
/// <param name="MovementType">The type: transfer, bank_fee, interest_income or interest_expense.</param>
/// <param name="BankAccountId">The bank account of the movement (the paying one of a transfer).</param>
/// <param name="CounterBankAccountId">The receiving bank account of a transfer.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Currency">The currency.</param>
/// <param name="MovementDate">The day.</param>
/// <param name="Description">The description.</param>
/// <param name="IdempotencyKey">The client key.</param>
/// <param name="JournalEntryId">The journal entry of the movement.</param>
/// <param name="CreatedAt">When the movement was recorded.</param>
public sealed record TreasuryMovementDto(
    Guid Id,
    string MovementType,
    Guid BankAccountId,
    Guid? CounterBankAccountId,
    decimal Amount,
    string Currency,
    DateOnly MovementDate,
    string Description,
    string IdempotencyKey,
    Guid? JournalEntryId,
    DateTime? CreatedAt);
