// <copyright file="OssListings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.TaxEngine;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>The grid columns of the returns.</summary>
public static class OssListings
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<TaxEngineOssReturn> Returns { get; } = new GridColumnMap<TaxEngineOssReturn>()
        .Add("id", x => x.Id)
        .Add("regime_type", x => x.RegimeType)
        .Add("quarter_period", x => x.QuarterPeriod)
        .Add("status", x => x.Status)
        .Add("transaction_count", x => x.TransactionCount)
        .Add("created_at", x => x.CreatedAt);
}
