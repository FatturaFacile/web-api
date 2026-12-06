// <copyright file="MatchLineContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// The documents and quantities of one line to evaluate.
/// </summary>
/// <param name="Position">The position of the line in the run.</param>
/// <param name="InvoiceLine">The invoice line.</param>
/// <param name="OrderLine">The order line it was aligned to.</param>
/// <param name="Order">The order.</param>
/// <param name="Received">The quantity received on the order line.</param>
/// <param name="AlreadyInvoiced">The quantity earlier invoices, and earlier lines of this invoice, billed.</param>
/// <param name="Factor">The factor that turns an order price into the invoice currency.</param>
public sealed record MatchLineContext(int Position, PassiveInvoiceLine InvoiceLine, PurchaseOrderLine OrderLine, PurchaseOrder Order, decimal Received, decimal AlreadyInvoiced, decimal Factor);
