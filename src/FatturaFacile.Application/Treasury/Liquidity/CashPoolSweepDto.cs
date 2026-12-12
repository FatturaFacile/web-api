// <copyright file="CashPoolSweepDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Liquidity;

/// <summary>
/// The result of the sweep of a cash pool (Laravel "LiquidityController::sweepPool").
/// </summary>
/// <param name="TransfersCount">The number of transfers made.</param>
/// <param name="Transfers">The transfers.</param>
public sealed record CashPoolSweepDto(int TransfersCount, IReadOnlyList<IntercompanyFundingDto> Transfers);
