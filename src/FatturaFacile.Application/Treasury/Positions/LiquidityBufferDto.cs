// <copyright file="LiquidityBufferDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Positions;

/// <summary>
/// The cash the company can use (Laravel "TreasuryPositionService::calculateLiquidityBuffer").
/// </summary>
/// <param name="TotalCash">The sum of the bank accounts that are in credit.</param>
/// <param name="AvailableCash">The cash less the cash blocked by guarantees, not below zero.</param>
/// <param name="BlockedCash">The cash blocked by the bank guarantees (the guarantees are a later slice of the module: zero).</param>
/// <param name="OverdraftUtilized">The sum of the bank accounts that are overdrawn.</param>
/// <param name="Currency">The currency.</param>
public sealed record LiquidityBufferDto(decimal TotalCash, decimal AvailableCash, decimal BlockedCash, decimal OverdraftUtilized, string Currency);
