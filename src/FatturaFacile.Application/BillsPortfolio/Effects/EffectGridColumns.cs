// <copyright file="EffectGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.BillsPortfolio;

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>The grid columns of the effects.</summary>
public static class EffectGridColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<PortfolioEffect> Map { get; } = new GridColumnMap<PortfolioEffect>()
        .Add("id", e => e.Id)
        .Add("protocol_number", e => e.ProtocolNumber)
        .Add("effect_type", e => e.EffectType)
        .Add("direction", e => e.Direction)
        .Add("status", e => e.Status)
        .Add("effect_number", e => e.EffectNumber)
        .Add("issue_date", e => e.IssueDate)
        .Add("due_date", e => e.DueDate)
        .Add("amount", e => e.Amount)
        .Add("currency", e => e.Currency)
        .Add("stamp_duty_status", e => e.StampDutyStatus)
        .Add("customer_id", e => e.CustomerId)
        .Add("supplier_id", e => e.SupplierId)
        .Add("bank_account_id", e => e.BankAccountId)
        .Add("drawee_name", e => e.DraweeName)
        .Add("created_at", e => e.CreatedAt);
}
