// <copyright file="CashPositionTotalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Positions;

/// <summary>
/// The cash of one currency in the cash position.
/// </summary>
/// <param name="Currency">The currency.</param>
/// <param name="Bank">The booked balance of the bank accounts.</param>
/// <param name="Cash">The cash of the cash registers.</param>
/// <param name="Total">The bank accounts and the cash registers together.</param>
public sealed record CashPositionTotalDto(string Currency, decimal Bank, decimal Cash, decimal Total);
