// <copyright file="CashPositionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Positions;

/// <summary>
/// The cash of the company: the active bank accounts and the active cash registers, with the totals by currency (Laravel
/// "LiquidityForecastService::position").
/// </summary>
/// <param name="AsOf">When the position was read.</param>
/// <param name="BankAccounts">The active bank accounts.</param>
/// <param name="CashRegisters">The active cash registers.</param>
/// <param name="Totals">The totals, one per currency.</param>
public sealed record CashPositionDto(
    DateTime AsOf,
    IReadOnlyList<CashPositionAccountDto> BankAccounts,
    IReadOnlyList<CashPositionRegisterDto> CashRegisters,
    IReadOnlyList<CashPositionTotalDto> Totals);
