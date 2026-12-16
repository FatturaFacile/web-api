// <copyright file="CurrencyFxRevaluationGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Currencies.Revaluations;

/// <summary>The grid columns of the revaluations.</summary>
public static class CurrencyFxRevaluationGridColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<CurrencyFxRevaluation> Map { get; } = new GridColumnMap<CurrencyFxRevaluation>()
        .Add("id", r => r.Id)
        .Add("status", r => r.Status)
        .Add("period_end", r => r.PeriodEnd)
        .Add("period_type", r => r.PeriodType)
        .Add("functional_currency", r => r.FunctionalCurrency)
        .Add("total_gain", r => r.TotalGain)
        .Add("total_loss", r => r.TotalLoss)
        .Add("net_result", r => r.NetResult)
        .Add("posted_at", r => r.PostedAt)
        .Add("created_at", r => r.CreatedAt);
}
