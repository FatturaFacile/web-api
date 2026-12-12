// <copyright file="CashPositionAccountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Positions;

/// <summary>
/// A bank account in the cash position.
/// </summary>
/// <param name="Id">The bank account.</param>
/// <param name="BankName">The bank.</param>
/// <param name="Iban">The IBAN.</param>
/// <param name="Currency">The currency.</param>
/// <param name="CurrentBalance">The booked balance.</param>
/// <param name="AvailableBalance">The available balance.</param>
/// <param name="OverdraftLimit">The overdraft limit.</param>
public sealed record CashPositionAccountDto(
    Guid Id,
    string BankName,
    string Iban,
    string Currency,
    decimal CurrentBalance,
    decimal AvailableBalance,
    decimal OverdraftLimit);
