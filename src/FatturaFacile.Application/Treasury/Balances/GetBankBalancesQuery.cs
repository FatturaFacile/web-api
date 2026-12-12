// <copyright file="GetBankBalancesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Treasury.Common;

namespace FatturaFacile.Application.Treasury.Balances;

/// <summary>
/// Reads the balance of every active bank account on a day ("GET /api/v1/treasury/balances").
/// </summary>
/// <param name="Date">The day, "yyyy-MM-dd", as sent; today when not sent.</param>
public sealed record GetBankBalancesQuery(string? Date) : IQuery<IReadOnlyList<BankAccountBalanceDto>>;
