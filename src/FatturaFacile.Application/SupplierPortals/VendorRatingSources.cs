// <copyright file="VendorRatingSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The purchasing and quality records the KPIs are measured on.</summary>
/// <param name="Orders">The purchase orders.</param>
/// <param name="OrderLines">The order lines.</param>
/// <param name="Receipts">The goods receipts.</param>
/// <param name="ReceiptLines">The receipt lines.</param>
/// <param name="Nonconformities">The non-conformity reports.</param>
/// <param name="MatchingRuns">The invoice matching runs.</param>
/// <param name="MatchLines">The invoice matching lines.</param>
public sealed record VendorRatingSources(
    IRepository<PurchaseOrder> Orders,
    IRepository<PurchaseOrderLine> OrderLines,
    IRepository<PurchaseReceipt> Receipts,
    IRepository<PurchaseReceiptLine> ReceiptLines,
    IRepository<QualityNonconformity> Nonconformities,
    IRepository<InvoiceMatchingRun> MatchingRuns,
    IRepository<InvoiceMatchLine> MatchLines);
