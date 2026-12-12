// <copyright file="IntradayAccountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Positions;

/// <summary>
/// A bank account in the intraday position (an account of the Laravel "TreasuryPositionService::getIntradayPosition").
/// </summary>
/// <param name="Id">The bank account.</param>
/// <param name="BankName">The bank.</param>
/// <param name="Iban">The IBAN.</param>
/// <param name="AccountType">The type of account.</param>
/// <param name="CurrentBalance">The booked balance.</param>
/// <param name="AvailableBalance">The available balance.</param>
/// <param name="OverdraftLimit">The overdraft limit.</param>
public sealed record IntradayAccountDto(
    Guid Id,
    string BankName,
    string Iban,
    string AccountType,
    decimal CurrentBalance,
    decimal AvailableBalance,
    decimal OverdraftLimit);
