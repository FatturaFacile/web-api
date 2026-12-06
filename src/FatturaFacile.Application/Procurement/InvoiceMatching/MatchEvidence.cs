// <copyright file="MatchEvidence.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Everything the engine needs to evaluate an invoice against an order: the documents, the goods received, what earlier
/// invoices billed and the tolerances. The engine itself reads nothing.
/// </summary>
/// <param name="Invoice">The supplier invoice.</param>
/// <param name="InvoiceLines">The lines of the invoice, by line number.</param>
/// <param name="Order">The purchase order.</param>
/// <param name="OrderLines">The lines of the order, by line number.</param>
/// <param name="Received">The goods received per order line (accepted less returned).</param>
/// <param name="PreviouslyInvoiced">The quantity per order line billed by the other cleared invoices.</param>
/// <param name="HeaderInvoiced">The value of the other cleared invoices that were matched as a whole.</param>
/// <param name="PriceFactor">The factor that turns an order price into the invoice currency, or <see langword="null"/> when no rate is known.</param>
/// <param name="Tolerances">The tolerances.</param>
public sealed record MatchEvidence(
    PassiveInvoice Invoice,
    IReadOnlyList<PassiveInvoiceLine> InvoiceLines,
    PurchaseOrder Order,
    IReadOnlyList<MatchOrderLine> OrderLines,
    IReadOnlyDictionary<Guid, decimal> Received,
    IReadOnlyDictionary<Guid, decimal> PreviouslyInvoiced,
    decimal HeaderInvoiced,
    decimal? PriceFactor,
    ToleranceBook Tolerances);
