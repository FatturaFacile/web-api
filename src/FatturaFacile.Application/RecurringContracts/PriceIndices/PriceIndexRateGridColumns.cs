// <copyright file="PriceIndexRateGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.RecurringContracts;

namespace FatturaFacile.Application.RecurringContracts.PriceIndices;

/// <summary>
/// The columns of the price index grid.
/// </summary>
public static class PriceIndexRateGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<PriceIndexRate> Map { get; } = new GridColumnMap<PriceIndexRate>()
        .Add("id", r => r.Id)
        .Add("index_type", r => r.IndexType)
        .Add("period", r => r.Period)
        .Add("index_value", r => r.IndexValue)
        .Add("published_at", r => r.PublishedAt)
        .Add("created_at", r => r.CreatedAt);
}
