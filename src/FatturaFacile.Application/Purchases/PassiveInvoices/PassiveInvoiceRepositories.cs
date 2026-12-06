// <copyright file="PassiveInvoiceRepositories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// The repositories of a received document and of what it owns, grouped to keep the receiver constructor small.
/// </summary>
/// <param name="Invoices">The document repository.</param>
/// <param name="Lines">The line repository.</param>
/// <param name="Withholdings">The withholding repository.</param>
public sealed record PassiveInvoiceRepositories(
    IRepository<PassiveInvoice> Invoices,
    IRepository<PassiveInvoiceLine> Lines,
    IRepository<PassiveInvoiceWithholding> Withholdings);
