// <copyright file="StatementLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// An account of a section of the income statement or the balance sheet.
/// </summary>
/// <param name="AccountId">The account.</param>
/// <param name="AccountCode">The account code.</param>
/// <param name="AccountName">The account name.</param>
/// <param name="Amount">The amount on the natural side of the account, with four decimals.</param>
/// <param name="CompareAmount">The amount of the comparison range, with four decimals; <see langword="null"/> without a comparison.</param>
public sealed record StatementLineDto(Guid AccountId, string AccountCode, string AccountName, string Amount, string? CompareAmount);
