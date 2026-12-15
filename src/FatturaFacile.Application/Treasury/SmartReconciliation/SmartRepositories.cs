// <copyright file="SmartRepositories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Settings;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>The data the smart reconciliation reads and writes.</summary>
/// <param name="Statements">The statements.</param>
/// <param name="Lines">The statement lines.</param>
/// <param name="Proposals">The proposals.</param>
/// <param name="Invoices">The customer invoices.</param>
/// <param name="PassiveInvoices">The supplier invoices.</param>
/// <param name="Contacts">The contacts.</param>
/// <param name="PaymentLines">The payments of the batches.</param>
/// <param name="Rates">The exchange rates.</param>
public sealed record SmartRepositories(
    IRepository<BankStatement> Statements,
    IRepository<BankStatementLine> Lines,
    IRepository<ReconciliationProposal> Proposals,
    IRepository<Invoice> Invoices,
    IRepository<PassiveInvoice> PassiveInvoices,
    IRepository<Contact> Contacts,
    IRepository<PaymentLine> PaymentLines,
    IRepository<ExchangeRate> Rates);
