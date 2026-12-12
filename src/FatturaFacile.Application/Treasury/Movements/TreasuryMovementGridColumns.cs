// <copyright file="TreasuryMovementGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.Movements;

/// <summary>
/// The columns of the treasury movements a grid may filter, sort and list.
/// </summary>
public static class TreasuryMovementGridColumns
{
    /// <summary>Gets the column map.</summary>
    public static GridColumnMap<TreasuryBankMovement> Map { get; } = new GridColumnMap<TreasuryBankMovement>()
        .Add("id", m => m.Id)
        .Add("movement_type", m => m.MovementType)
        .Add("bank_account_id", m => m.BankAccountId)
        .Add("counter_bank_account_id", m => m.CounterBankAccountId)
        .Add("amount", m => m.Amount)
        .Add("currency", m => m.Currency)
        .Add("movement_date", m => m.MovementDate)
        .Add("description", m => m.Description)
        .Add("created_at", m => m.CreatedAt);
}
