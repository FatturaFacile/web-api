// <copyright file="ReceivableLedgerFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The filters of the receivables ledger of a customer.
/// </summary>
/// <param name="DocumentType">Keeps one document type ("invoice" or "debit_note").</param>
/// <param name="Currency">Keeps one currency.</param>
/// <param name="Status">Keeps one stored item status.</param>
/// <param name="From">The first day of the movements to return.</param>
/// <param name="To">The last day of the movements to return.</param>
public sealed record ReceivableLedgerFilter(string? DocumentType = null, string? Currency = null, string? Status = null, DateOnly? From = null, DateOnly? To = null);
