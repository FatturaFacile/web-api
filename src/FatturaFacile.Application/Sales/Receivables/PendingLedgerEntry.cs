// <copyright file="PendingLedgerEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// A document or payment that still has to be written to the customer ledger.
/// </summary>
/// <param name="Date">The date of the movement.</param>
/// <param name="Order">The order of the movements of one day: invoices, credit notes, then payments.</param>
/// <param name="Invoice">The invoice or credit note, or the invoice a payment belongs to.</param>
/// <param name="Payment">The payment, for a payment movement.</param>
internal sealed record PendingLedgerEntry(DateOnly Date, int Order, Invoice Invoice, InvoicePayment? Payment);
