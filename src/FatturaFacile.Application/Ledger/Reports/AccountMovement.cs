// <copyright file="AccountMovement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// The debit and credit posted on an account over a range of dates, in the accounting currency.
/// </summary>
/// <param name="AccountId">The account.</param>
/// <param name="AccountCode">The account code.</param>
/// <param name="AccountName">The account name.</param>
/// <param name="AccountType">The account type.</param>
/// <param name="Debit">The debit.</param>
/// <param name="Credit">The credit.</param>
public sealed record AccountMovement(Guid AccountId, string AccountCode, string AccountName, string AccountType, decimal Debit, decimal Credit)
{
    /// <summary>
    /// Gets the net movement: debit less credit.
    /// </summary>
    public decimal Net => Debit - Credit;
}
