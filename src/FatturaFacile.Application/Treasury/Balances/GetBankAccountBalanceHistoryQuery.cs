// <copyright file="GetBankAccountBalanceHistoryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Treasury.Common;

namespace FatturaFacile.Application.Treasury.Balances;

/// <summary>
/// Reads the day by day balance of one bank account over at most a year ("GET /api/v1/treasury/bank-accounts/{id}/balances").
/// </summary>
/// <param name="BankAccountId">The bank account.</param>
/// <param name="FromDate">The first day, "yyyy-MM-dd"; the first day of the month of the last day when not sent.</param>
/// <param name="ToDate">The last day, "yyyy-MM-dd"; today when not sent.</param>
public sealed record GetBankAccountBalanceHistoryQuery(Guid BankAccountId, string? FromDate, string? ToDate) : IQuery<BankBalanceHistoryDto>;
