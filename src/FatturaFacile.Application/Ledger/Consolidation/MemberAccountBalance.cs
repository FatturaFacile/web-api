// <copyright file="MemberAccountBalance.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// The balance of one account of a member company, in the currency of the member: the balance sheet accounts cumulative to the end
/// of the period, the income statement accounts for the fiscal year to date.
/// </summary>
/// <param name="AccountId">The account of the member.</param>
/// <param name="AccountCode">The account code.</param>
/// <param name="AccountName">The account name.</param>
/// <param name="AccountType">The account type.</param>
/// <param name="Net">The balance: debit less credit.</param>
public sealed record MemberAccountBalance(Guid AccountId, string AccountCode, string AccountName, string AccountType, decimal Net);
