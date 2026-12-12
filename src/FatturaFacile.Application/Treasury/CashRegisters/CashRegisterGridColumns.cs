// <copyright file="CashRegisterGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.CashRegisters;

/// <summary>
/// The columns of the cash registers, the movements and the closings a grid may filter, sort and list.
/// </summary>
public static class CashRegisterGridColumns
{
    /// <summary>Gets the column map of the cash registers.</summary>
    public static GridColumnMap<CashRegister> Registers { get; } = new GridColumnMap<CashRegister>()
        .Add("id", r => r.Id)
        .Add("code", r => r.Code)
        .Add("name", r => r.Name)
        .Add("currency", r => r.Currency)
        .Add("gl_account_id", r => r.GlAccountId)
        .Add("opening_balance", r => r.OpeningBalance)
        .Add("current_balance", r => r.CurrentBalance)
        .Add("last_closed_date", r => r.LastClosedDate)
        .Add("is_active", r => r.IsActive);

    /// <summary>Gets the column map of the movements.</summary>
    public static GridColumnMap<CashMovement> Movements { get; } = new GridColumnMap<CashMovement>()
        .Add("id", m => m.Id)
        .Add("movement_date", m => m.MovementDate)
        .Add("direction", m => m.Direction)
        .Add("payment_method", m => m.PaymentMethod)
        .Add("amount", m => m.Amount)
        .Add("counter_account_id", m => m.CounterAccountId)
        .Add("description", m => m.Description)
        .Add("reference", m => m.Reference)
        .Add("created_at", m => m.CreatedAt);

    /// <summary>Gets the column map of the closings.</summary>
    public static GridColumnMap<CashClosing> Closings { get; } = new GridColumnMap<CashClosing>()
        .Add("id", c => c.Id)
        .Add("closing_date", c => c.ClosingDate)
        .Add("opening_balance", c => c.OpeningBalance)
        .Add("total_in", c => c.TotalIn)
        .Add("total_out", c => c.TotalOut)
        .Add("expected_balance", c => c.ExpectedBalance)
        .Add("counted_balance", c => c.CountedBalance)
        .Add("difference", c => c.Difference)
        .Add("created_at", c => c.CreatedAt);
}
