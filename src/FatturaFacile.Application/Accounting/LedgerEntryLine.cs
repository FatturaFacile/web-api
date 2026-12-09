// <copyright file="LedgerEntryLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Accounting;

/// <summary>
/// One line of an automatic posting: an account of the module chart and the amount on one side.
/// </summary>
/// <param name="AccountId">The module ledger account.</param>
/// <param name="Debit">The debit amount.</param>
/// <param name="Credit">The credit amount.</param>
public sealed record LedgerEntryLine(Guid AccountId, decimal Debit, decimal Credit);
