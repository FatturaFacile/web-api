// <copyright file="MpsBalanceFindingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterSchedule.Queries;

/// <summary>A bucket with a negative or low balance.</summary>
/// <param name="ScheduleId">The item schedule.</param>
/// <param name="ItemCode">The item code.</param>
/// <param name="PeriodStart">The first day.</param>
/// <param name="Pab">The balance.</param>
/// <param name="SafetyStock">The safety stock, for low balances.</param>
public sealed record MpsBalanceFindingDto(Guid ScheduleId, string ItemCode, DateOnly PeriodStart, decimal Pab, decimal? SafetyStock);
