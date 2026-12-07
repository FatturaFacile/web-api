// <copyright file="CashFlowLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Statements;

/// <summary>
/// A line of a section of the cash flow statement: the effect of net income, or of the movement of one account, on cash.
/// </summary>
/// <param name="Category">The reporting class of the account, or "net_income" for the result of the range and "non_cash_counterpart" for the non-cash expenses taken back in the investing activities.</param>
/// <param name="AccountId">The account; <see langword="null"/> for the net income line.</param>
/// <param name="AccountCode">The account code.</param>
/// <param name="AccountName">The account name.</param>
/// <param name="Amount">The effect on cash with four decimals: an increase is positive.</param>
public sealed record CashFlowLineDto(string Category, Guid? AccountId, string? AccountCode, string? AccountName, string Amount);
