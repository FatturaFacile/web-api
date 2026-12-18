// <copyright file="RetainerTotals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Retainer;

/// <summary>
/// The figures of the prepaid retainer (hour bank) of a contract: the allowance plus the top-ups, less what the approved hours burned.
/// The bank is counted in hours when hours were prepaid, else in amount.
/// </summary>
/// <param name="ByHours">Whether the bank is counted in hours.</param>
/// <param name="ToppedHours">The hours topped up.</param>
/// <param name="ToppedAmount">The amount topped up.</param>
/// <param name="UsedHours">The hours burned.</param>
/// <param name="UsedAmount">The amount burned.</param>
/// <param name="TotalHours">The hours of the allowance and the top-ups.</param>
/// <param name="TotalAmount">The amount of the allowance and the top-ups.</param>
/// <param name="RemainingHours">The hours left.</param>
/// <param name="RemainingAmount">The amount left.</param>
/// <param name="Percent">What is left, as a percentage of the bank.</param>
/// <param name="IsLow">Whether the balance fell to the threshold of the contract.</param>
public sealed record RetainerTotals(
    bool ByHours,
    decimal ToppedHours,
    decimal ToppedAmount,
    decimal UsedHours,
    decimal UsedAmount,
    decimal TotalHours,
    decimal TotalAmount,
    decimal RemainingHours,
    decimal RemainingAmount,
    decimal Percent,
    bool IsLow)
{
    /// <summary>Computes the figures of a contract from its movements.</summary>
    /// <param name="contract">The contract.</param>
    /// <param name="entries">The movements of the contract.</param>
    /// <returns>The figures.</returns>
    public static RetainerTotals Of(PrjBillingContract contract, IEnumerable<PrjRetainerLedgerEntry> entries)
    {
        ArgumentNullException.ThrowIfNull(contract);
        ArgumentNullException.ThrowIfNull(entries);
        var moves = entries.ToList();
        var topUps = moves.Where(e => string.Equals(e.EntryType, PrjBillingVocabulary.RetainerTopUp, StringComparison.Ordinal)).ToList();
        var uses = moves.Where(e => string.Equals(e.EntryType, PrjBillingVocabulary.RetainerConsumption, StringComparison.Ordinal)).ToList();
        var toppedHours = topUps.Sum(e => e.Hours);
        var toppedAmount = topUps.Sum(e => e.Amount);
        var usedHours = uses.Sum(e => e.Hours);
        var usedAmount = uses.Sum(e => e.Amount);
        var totalHours = contract.PrepaidHoursAllowance + toppedHours;
        var totalAmount = contract.PrepaidAmountAllowance + toppedAmount;
        var remainingHours = totalHours - usedHours;
        var remainingAmount = totalAmount - usedAmount;
        var byHours = totalHours > 0m;
        var whole = byHours ? totalHours : totalAmount;
        var left = byHours ? remainingHours : remainingAmount;
        var percent = whole == 0m ? 0m : CostFigures.Amount(left / whole * 100m);
        var isLow = (totalHours > 0m || totalAmount > 0m) && percent <= contract.LowBalanceAlertThresholdPercent;
        return new RetainerTotals(byHours, toppedHours, toppedAmount, usedHours, usedAmount, totalHours, totalAmount, remainingHours, remainingAmount, percent, isLow);
    }

    /// <summary>Describes the figures for a contract to the caller.</summary>
    /// <param name="contract">The contract.</param>
    /// <returns>The balance.</returns>
    public RetainerBalanceDto ToDto(PrjBillingContract contract)
    {
        ArgumentNullException.ThrowIfNull(contract);
        return new RetainerBalanceDto
        {
            Unit = ByHours ? "hours" : "amount",
            AllowanceHours = CostFigures.Amount(contract.PrepaidHoursAllowance),
            AllowanceAmount = CostFigures.Amount(contract.PrepaidAmountAllowance),
            ToppedUpHours = CostFigures.Amount(ToppedHours),
            ToppedUpAmount = CostFigures.Amount(ToppedAmount),
            ConsumedHours = CostFigures.Amount(UsedHours),
            ConsumedAmount = CostFigures.Amount(UsedAmount),
            RemainingHours = CostFigures.Amount(RemainingHours),
            RemainingAmount = CostFigures.Amount(RemainingAmount),
            RemainingPercent = Percent,
            LowBalanceThresholdPercent = CostFigures.Amount(contract.LowBalanceAlertThresholdPercent),
            IsLowBalance = IsLow,
        };
    }
}
