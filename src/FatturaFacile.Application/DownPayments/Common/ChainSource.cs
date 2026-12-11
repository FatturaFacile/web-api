// <copyright file="ChainSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// What a chain is built from, read once from its source document: the customer, the currency and the net of the supply per VAT rate.
/// The order is the one the advance invoices bill: the source itself, or the order a quote was converted into.
/// </summary>
/// <param name="Type">The kind of source.</param>
/// <param name="Id">The source document.</param>
/// <param name="Number">The number of the source document.</param>
/// <param name="CustomerId">The customer.</param>
/// <param name="CustomerName">The name of the customer.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Jurisdiction">The jurisdiction of the company, "IT" or "CH".</param>
/// <param name="SalesOrderId">The order the invoices bill.</param>
/// <param name="Bases">The net per VAT rate.</param>
/// <param name="SupplyLines">The lines of a contract source.</param>
public sealed record ChainSource(
    string Type,
    Guid Id,
    string? Number,
    Guid CustomerId,
    string? CustomerName,
    string Currency,
    string Jurisdiction,
    Guid? SalesOrderId,
    IReadOnlyList<VatBase> Bases,
    IReadOnlyList<SupplyLine>? SupplyLines = null);
