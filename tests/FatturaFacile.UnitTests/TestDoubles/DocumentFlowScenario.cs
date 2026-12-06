// <copyright file="DocumentFlowScenario.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// A complete purchasing chain: requisition, request for quotation, framework agreement, order, receipt, invoice with a current
/// matching run, return and credit note.
/// </summary>
/// <param name="Supplier">The supplier.</param>
/// <param name="Requisition">The requisition.</param>
/// <param name="Rfq">The request for quotation.</param>
/// <param name="Contract">The framework agreement.</param>
/// <param name="Order">The order.</param>
/// <param name="Line">The only line of the order.</param>
/// <param name="Receipt">The goods receipt.</param>
/// <param name="Invoice">The supplier invoice.</param>
/// <param name="Run">The current matching run of the invoice.</param>
/// <param name="Return">The purchase return.</param>
/// <param name="CreditNote">The credit note of the return.</param>
public sealed record DocumentFlowScenario(
    Supplier Supplier,
    PurchaseRequisition Requisition,
    Rfq Rfq,
    SupplierContract Contract,
    PurchaseOrder Order,
    PurchaseOrderLine Line,
    PurchaseReceipt Receipt,
    PassiveInvoice Invoice,
    InvoiceMatchingRun Run,
    PurchaseReturn Return,
    PassiveInvoice CreditNote);
