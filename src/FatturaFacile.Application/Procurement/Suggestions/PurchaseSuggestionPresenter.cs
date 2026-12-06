// <copyright file="PurchaseSuggestionPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.Suggestions;

/// <summary>
/// Maps purchase suggestions to their response.
/// </summary>
public static class PurchaseSuggestionPresenter
{
    private const int Scale = 4;

    /// <summary>
    /// Maps a suggestion.
    /// </summary>
    /// <param name="suggestion">The suggestion.</param>
    /// <returns>The response.</returns>
    public static PurchaseSuggestionDto Map(PurchaseSuggestion suggestion)
    {
        ArgumentNullException.ThrowIfNull(suggestion);
        return new PurchaseSuggestionDto(
            suggestion.Id,
            suggestion.Source,
            suggestion.SourceId,
            suggestion.StockItemId,
            suggestion.WarehouseId,
            suggestion.SupplierId,
            suggestion.SupplierCatalogId,
            suggestion.Description,
            ProcurementDecimal.Text(suggestion.Quantity, Scale),
            suggestion.Uom,
            ProcurementDecimal.Text(suggestion.UnitPrice, Scale),
            suggestion.RequiredByDate,
            suggestion.Status,
            suggestion.PurchaseOrderId);
    }
}
