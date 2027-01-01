// <copyright file="ComparisonRepositories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Settings;
using FatturaFacile.Domain.SupplierCatalogs;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>The tables a price comparison reads.</summary>
/// <param name="Items">The items.</param>
/// <param name="Quotes">The quotes.</param>
/// <param name="QuoteItems">The quote items.</param>
/// <param name="Boms">The boms.</param>
/// <param name="BomLines">The bom lines.</param>
/// <param name="ManufacturingItems">The manufacturing items.</param>
/// <param name="Requisitions">The requisitions.</param>
/// <param name="RequisitionLines">The requisition lines.</param>
/// <param name="SupplierCatalogs">The supplier catalogs.</param>
/// <param name="Products">The products.</param>
/// <param name="Rates">The rates.</param>
/// <param name="Tenants">The tenants.</param>
public sealed record ComparisonRepositories(
    IRepository<ExternalCatalogItem> Items,
    IRepository<Quote> Quotes,
    IRepository<QuoteItem> QuoteItems,
    IRepository<BillOfMaterials> Boms,
    IRepository<BillOfMaterialsComponent> BomLines,
    IRepository<ManufacturingItem> ManufacturingItems,
    IRepository<PurchaseRequisition> Requisitions,
    IRepository<PurchaseRequisitionLine> RequisitionLines,
    IRepository<SupplierCatalog> SupplierCatalogs,
    IRepository<CatalogProduct> Products,
    IRepository<ExchangeRate> Rates,
    IRepository<Tenant> Tenants);
