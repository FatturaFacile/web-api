// <copyright file="RunInvoicingRepositories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.TransferPricing;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The records the invoicing of a run reads and writes.</summary>
/// <param name="Agreements">The agreements.</param>
/// <param name="Runs">The runs.</param>
/// <param name="Lines">The run lines.</param>
/// <param name="RunInvoices">The run invoices.</param>
/// <param name="Invoices">The issued documents of the provider.</param>
public sealed record RunInvoicingRepositories(
    IRepository<TransferPricingAgreement> Agreements,
    IRepository<TransferPricingRun> Runs,
    IRepository<TransferPricingRunLine> Lines,
    IRepository<TransferPricingRunInvoice> RunInvoices,
    IRepository<Invoice> Invoices);
