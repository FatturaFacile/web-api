// <copyright file="BankingRepositories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// The repositories of the statements, of their lines and rules, and of the invoices and payments that a line settles, grouped to
/// keep the constructors of the reconciliation services small.
/// </summary>
/// <param name="Statements">The statement repository.</param>
/// <param name="Lines">The line repository.</param>
/// <param name="Rules">The reconciliation rule repository.</param>
/// <param name="Invoices">The customer invoice repository.</param>
/// <param name="InvoicePayments">The customer receipt repository.</param>
/// <param name="PassiveInvoices">The supplier invoice repository.</param>
/// <param name="SupplierPayments">The supplier payment repository.</param>
public sealed record BankingRepositories(
    IRepository<BankStatement> Statements,
    IRepository<BankStatementLine> Lines,
    IRepository<BankReconciliationRule> Rules,
    IRepository<Invoice> Invoices,
    IRepository<InvoicePayment> InvoicePayments,
    IRepository<PassiveInvoice> PassiveInvoices,
    IRepository<SupplierPayment> SupplierPayments);
