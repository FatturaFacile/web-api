// <copyright file="AccountBalanceRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// The debit and credit of an account in the accounting currency, summed over some postings.
/// </summary>
/// <param name="AccountId">The account.</param>
/// <param name="AccountCode">The account code.</param>
/// <param name="AccountType">The account type.</param>
/// <param name="Debit">The sum of the debits.</param>
/// <param name="Credit">The sum of the credits.</param>
public sealed record AccountBalanceRow(Guid AccountId, string AccountCode, string AccountType, decimal Debit, decimal Credit);
