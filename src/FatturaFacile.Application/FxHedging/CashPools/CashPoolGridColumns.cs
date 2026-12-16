// <copyright file="CashPoolGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>The columns of the list of cash pools.</summary>
public static class CashPoolGridColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<FxCashPool> Map { get; } = new GridColumnMap<FxCashPool>()
        .Add("id", p => p.Id)
        .Add("pool_code", p => p.PoolCode)
        .Add("pool_name", p => p.PoolName)
        .Add("currency", p => p.Currency)
        .Add("pooling_type", p => p.PoolingType)
        .Add("target_balance_amount", p => p.TargetBalanceAmount)
        .Add("status", p => p.Status)
        .Add("created_at", p => p.CreatedAt);
}
