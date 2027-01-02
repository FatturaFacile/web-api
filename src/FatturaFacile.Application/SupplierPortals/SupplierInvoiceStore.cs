// <copyright file="SupplierInvoiceStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The repositories of the invoices of the supplier portal.</summary>
/// <param name="Invoices">The passive invoices.</param>
/// <param name="Submissions">What suppliers uploaded.</param>
/// <param name="Payments">The payments.</param>
/// <param name="Orders">The purchase orders.</param>
/// <param name="Lines">The order lines.</param>
/// <param name="Matches">The three-way match log.</param>
/// <param name="Asns">The shipping notices.</param>
public sealed record SupplierInvoiceStore(
    IRepository<PassiveInvoice> Invoices,
    IRepository<SupplierInvoiceSubmission> Submissions,
    IRepository<SupplierPayment> Payments,
    IRepository<PurchaseOrder> Orders,
    IRepository<PurchaseOrderLine> Lines,
    IRepository<ThreeWayMatchLog> Matches,
    IRepository<SupplierAsn> Asns);
