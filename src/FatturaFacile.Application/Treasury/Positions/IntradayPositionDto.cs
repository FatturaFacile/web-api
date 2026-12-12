// <copyright file="IntradayPositionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Positions;

/// <summary>
/// The cash of the active bank accounts right now, by currency, with the totals in the base currency (Laravel
/// "TreasuryPositionService::getIntradayPosition").
/// </summary>
/// <param name="AsOf">When the position was read.</param>
/// <param name="TenantId">The company.</param>
/// <param name="CompanyId">The company filter, as sent.</param>
/// <param name="BaseCurrency">The currency of the totals.</param>
/// <param name="TotalLedgerBalanceBase">The booked balance of the accounts in the base currency.</param>
/// <param name="TotalAvailableBalanceBase">The available balance of the accounts in the base currency.</param>
/// <param name="TotalOverdraftFacilityBase">The overdraft limits of the accounts in the base currency.</param>
/// <param name="PositionsByCurrency">The positions, one per currency.</param>
public sealed record IntradayPositionDto(
    DateTime AsOf,
    Guid? TenantId,
    string? CompanyId,
    string BaseCurrency,
    decimal TotalLedgerBalanceBase,
    decimal TotalAvailableBalanceBase,
    decimal TotalOverdraftFacilityBase,
    IReadOnlyList<IntradayCurrencyDto> PositionsByCurrency);
