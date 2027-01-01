// <copyright file="CatalogImportRepositories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.SupplierCatalogs;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>The tables an import reads and writes.</summary>
/// <param name="Imports">The imports.</param>
/// <param name="Items">The items.</param>
/// <param name="Matrices">The matrices.</param>
/// <param name="Reports">The reports.</param>
/// <param name="Diffs">The diffs.</param>
/// <param name="QuoteItems">The quote items.</param>
/// <param name="Quotes">The quotes.</param>
/// <param name="BomLines">The bom lines.</param>
/// <param name="ManufacturingItems">The manufacturing items.</param>
public sealed record CatalogImportRepositories(
    IRepository<ExternalCatalogImport> Imports,
    IRepository<ExternalCatalogItem> Items,
    IRepository<SupplierDiscountMatrix> Matrices,
    IRepository<CatalogPriceDiffReport> Reports,
    IRepository<CatalogPriceDiffItem> Diffs,
    IRepository<QuoteItem> QuoteItems,
    IRepository<Quote> Quotes,
    IRepository<BillOfMaterialsComponent> BomLines,
    IRepository<ManufacturingItem> ManufacturingItems);
