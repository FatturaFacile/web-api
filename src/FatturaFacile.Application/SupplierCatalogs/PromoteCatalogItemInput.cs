// <copyright file="PromoteCatalogItemInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>The sale price choice of a promotion.</summary>
public sealed class PromoteCatalogItemInput
{
    /// <summary>Gets or sets the markup percent.</summary>
    public decimal? MarkupPercent { get; set; }

    /// <summary>Gets or sets the sale price.</summary>
    public decimal? SalePrice { get; set; }
}
