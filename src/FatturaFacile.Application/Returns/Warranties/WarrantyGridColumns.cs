// <copyright file="WarrantyGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.Warranties;

/// <summary>
/// The columns of the warranty grid.
/// </summary>
public static class WarrantyGridColumns
{
    /// <summary>Gets the column map.</summary>
    public static GridColumnMap<Warranty> Map { get; } = new GridColumnMap<Warranty>()
        .Add("id", w => w.Id)
        .Add("product_id", w => w.ProductId)
        .Add("contact_id", w => w.ContactId)
        .Add("serial_number", w => w.SerialNumber)
        .Add("lot_number", w => w.LotNumber)
        .Add("starts_on", w => w.StartsOn)
        .Add("ends_on", w => w.EndsOn)
        .Add("coverage_type", w => w.CoverageType)
        .Add("status", w => w.Status)
        .Add("created_at", w => w.CreatedAt);
}
