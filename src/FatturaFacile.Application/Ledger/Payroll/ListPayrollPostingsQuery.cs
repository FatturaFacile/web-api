// <copyright file="ListPayrollPostingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Payroll;

/// <summary>
/// Lists the payroll runs and their state towards the ledger, latest run date first (Laravel "PayrollLedgerController@postings").
/// </summary>
/// <param name="Status">The status filter, if any.</param>
public sealed record ListPayrollPostingsQuery(string? Status) : IQuery<IReadOnlyList<PayrollLedgerPostingDto>>;
