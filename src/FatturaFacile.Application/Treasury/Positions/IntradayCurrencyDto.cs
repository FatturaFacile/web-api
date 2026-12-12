// <copyright file="IntradayCurrencyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Positions;

/// <summary>
/// The bank accounts of one currency in the intraday position.
/// </summary>
/// <param name="Currency">The currency.</param>
/// <param name="LedgerBalance">The booked balance of the accounts.</param>
/// <param name="AvailableBalance">The available balance of the accounts.</param>
/// <param name="OverdraftLimit">The overdraft limits of the accounts.</param>
/// <param name="AccountCount">The number of accounts.</param>
/// <param name="Accounts">The accounts.</param>
public sealed record IntradayCurrencyDto(
    string Currency,
    decimal LedgerBalance,
    decimal AvailableBalance,
    decimal OverdraftLimit,
    int AccountCount,
    IReadOnlyList<IntradayAccountDto> Accounts);
