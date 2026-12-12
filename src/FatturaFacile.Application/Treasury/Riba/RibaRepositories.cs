// <copyright file="RibaRepositories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// The repositories of the Ri.Ba. collections, grouped to keep the constructors of the handlers small.
/// </summary>
/// <param name="BankAccounts">The bank accounts.</param>
/// <param name="Batches">The payment batches.</param>
/// <param name="Lines">The payment lines.</param>
/// <param name="Presentations">The Ri.Ba. presentations.</param>
/// <param name="Receipts">The Ri.Ba. receipts.</param>
/// <param name="Invoices">The customer invoices.</param>
/// <param name="InvoicePayments">The collections of the customer invoices.</param>
public sealed record RibaRepositories(
    IRepository<BankAccount> BankAccounts,
    IRepository<PaymentBatch> Batches,
    IRepository<PaymentLine> Lines,
    IRepository<RibaPresentation> Presentations,
    IRepository<RibaReceipt> Receipts,
    IRepository<Invoice> Invoices,
    IRepository<InvoicePayment> InvoicePayments);
