// <copyright file="FxSweepCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>
/// Plans the daily sweep of a cash pool (Laravel "CashPoolSweepCalculator").
/// Zero balancing: every participant account goes to 0.00; a positive balance moves up to the master account, a negative one is funded down.
/// Target balancing: every account goes to the pool target; a participant with a floor and/or a ceiling is left alone while the balance stays in the band.
/// Notional pooling: no cash moves; the offset is virtual (the balances stay, the pooled position is recorded for the interest).
/// </summary>
public static class FxSweepCalculator
{
    /// <summary>Plans the transfers.</summary>
    /// <param name="poolingType">The pooling technique, see <see cref="FxPoolingTypes"/>.</param>
    /// <param name="targetBalance">The target balance of a target balancing pool.</param>
    /// <param name="participants">The accounts of the participants.</param>
    /// <returns>The plan.</returns>
    public static FxSweepPlan Plan(string poolingType, decimal targetBalance, IReadOnlyList<FxSweepInput> participants)
    {
        ArgumentNullException.ThrowIfNull(poolingType);
        ArgumentNullException.ThrowIfNull(participants);
        var transfers = new List<FxSweepTransfer>();
        var net = 0m;
        var up = 0m;
        var down = 0m;
        var virtualOffset = string.Equals(poolingType, FxPoolingTypes.NotionalPooling, StringComparison.Ordinal);
        var target = string.Equals(poolingType, FxPoolingTypes.TargetBalancing, StringComparison.Ordinal) ? FxFormat.Money(targetBalance) : 0m;
        foreach (var participant in participants)
        {
            var balance = FxFormat.Money(participant.Balance);
            var amount = Amount(poolingType, balance, target, participant.Floor, participant.Ceiling);
            transfers.Add(new FxSweepTransfer(participant.ParticipantId, balance, amount, virtualOffset ? balance : FxFormat.Money(balance - amount), Direction(amount, virtualOffset), virtualOffset));
            net += amount;
            if (amount > 0m)
            {
                up += amount;
            }
            else if (amount < 0m)
            {
                down += Math.Abs(amount);
            }
        }

        return new FxSweepPlan(transfers, FxFormat.Money(net), FxFormat.Money(up), FxFormat.Money(down));
    }

    private static string Direction(decimal amount, bool virtualOffset)
    {
        return (amount, virtualOffset) switch
        {
            (0m, _) => FxSweepDirections.None,
            (_, true) => FxSweepDirections.Virtual,
            _ when amount > 0m => FxSweepDirections.Upstream,
            _ => FxSweepDirections.Downstream,
        };
    }

    private static decimal Amount(string poolingType, decimal balance, decimal target, decimal? floor, decimal? ceiling)
    {
        if (string.Equals(poolingType, FxPoolingTypes.TargetBalancing, StringComparison.Ordinal) && (floor is not null || ceiling is not null))
        {
            var belowFloor = floor is { } low && balance < low;
            var aboveCeiling = ceiling is { } high && balance > high;
            if (!belowFloor && !aboveCeiling)
            {
                return 0m;
            }
        }

        return FxFormat.Money(balance - (string.Equals(poolingType, FxPoolingTypes.NotionalPooling, StringComparison.Ordinal) ? 0m : target));
    }
}
