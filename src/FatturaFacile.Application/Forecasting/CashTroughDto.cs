// <copyright file="CashTroughDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>The lowest expected balance of a projection.</summary>
/// <param name="Date">The day it is reached.</param>
/// <param name="Balance">The balance.</param>
public sealed record CashTroughDto(string Date, decimal Balance)
{
    /// <summary>Finds the lowest expected (p50) balance.</summary>
    /// <param name="days">The buckets.</param>
    /// <returns>The first day with the lowest balance, or <see langword="null"/> without buckets.</returns>
    public static CashTroughDto? Of(IReadOnlyList<DailyProjectionDto> days)
    {
        ArgumentNullException.ThrowIfNull(days);
        var lowest = days.MinBy(d => d.Balance.P50);
        return lowest is null ? null : new CashTroughDto(lowest.Date, lowest.Balance.P50);
    }
}
