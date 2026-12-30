// <copyright file="RetailReturnListings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.FiscalRetail;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The grid columns of the returns.</summary>
public static class RetailReturnListings
{
    /// <summary>Gets the columns of the return list.</summary>
    public static GridColumnMap<RetailReturn> Returns { get; } = new GridColumnMap<RetailReturn>()
        .Add("number", x => x.Number)
        .Add("refund_method", x => x.RefundMethod)
        .Add("total_gross", x => x.TotalGross)
        .Add("created_at", x => x.CreatedAt);
}
