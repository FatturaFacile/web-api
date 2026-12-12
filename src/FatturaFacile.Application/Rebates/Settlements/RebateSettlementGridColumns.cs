// <copyright file="RebateSettlementGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Rebates;

namespace FatturaFacile.Application.Rebates.Settlements;

/// <summary>
/// The columns of the settlements a grid may filter, sort and list.
/// </summary>
public static class RebateSettlementGridColumns
{
    /// <summary>Gets the column map.</summary>
    public static GridColumnMap<RebateSettlement> Map { get; } = new GridColumnMap<RebateSettlement>()
        .Add("id", s => s.Id)
        .Add("agreement_id", s => s.AgreementId)
        .Add("amount", s => s.Amount)
        .Add("currency", s => s.Currency)
        .Add("settlement_type", s => s.SettlementType)
        .Add("settled_on", s => s.SettledOn)
        .Add("status", s => s.Status)
        .Add("execution_mode", s => s.ExecutionMode)
        .Add("created_at", s => s.CreatedAt);
}
