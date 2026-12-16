// <copyright file="PendingInvoiceLineColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.AssetManagement.Assets;

/// <summary>The grid columns of the pending invoice lines.</summary>
public static class PendingInvoiceLineColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<PassiveInvoiceLine> Map { get; } = new GridColumnMap<PassiveInvoiceLine>()
        .Add("id", l => l.Id)
        .Add("passive_invoice_id", l => l.PassiveInvoiceId)
        .Add("description", l => l.Description)
        .Add("line_total", l => l.LineTotal)
        .Add("is_capital_asset", l => l.IsCapitalAsset)
        .Add("asset_category_id", l => l.AssetCategoryId)
        .Add("created_at", l => l.CreatedAt);
}
