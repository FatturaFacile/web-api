// <copyright file="PortfolioPayables.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Payables;
using FatturaFacile.Application.Purchases.SupplierInvoices;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BillsPortfolio.Common;

/// <summary>
/// The supplier ledger services a settlement by a payable bill needs, grouped to keep the constructors small.
/// </summary>
/// <param name="Items">The supplier open items.</param>
/// <param name="Invoices">The supplier invoices.</param>
/// <param name="Recorder">The supplier payment recorder.</param>
/// <param name="Synchronizer">The open item synchronizer.</param>
/// <param name="Events">The open item events.</param>
/// <param name="Payments">The supplier payments.</param>
public sealed record PortfolioPayables(
    IRepository<PayableOpenItem> Items,
    IRepository<PassiveInvoice> Invoices,
    SupplierPaymentRecorder Recorder,
    PayableOpenItemSynchronizer Synchronizer,
    PayableEventLog Events,
    IRepository<SupplierPayment> Payments);
