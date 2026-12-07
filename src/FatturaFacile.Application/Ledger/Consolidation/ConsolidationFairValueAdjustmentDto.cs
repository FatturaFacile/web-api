// <copyright file="ConsolidationFairValueAdjustmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// A fair value adjustment of an acquisition as the API returns it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="AccountCode">The code of the adjusted account.</param>
/// <param name="AccountName">The name of the adjusted account.</param>
/// <param name="AccountType">The kind of account: asset or liability.</param>
/// <param name="Amount">The adjustment with four decimals.</param>
/// <param name="UsefulLifeYears">The years over which the adjustment is released.</param>
public sealed record ConsolidationFairValueAdjustmentDto(Guid Id, string AccountCode, string? AccountName, string AccountType, string Amount, int? UsefulLifeYears)
{
    /// <summary>
    /// Builds the DTO of an adjustment.
    /// </summary>
    /// <param name="adjustment">The adjustment.</param>
    /// <returns>The DTO.</returns>
    public static ConsolidationFairValueAdjustmentDto From(ConsolidationFairValueAdjustment adjustment)
    {
        ArgumentNullException.ThrowIfNull(adjustment);
        return new ConsolidationFairValueAdjustmentDto(
            adjustment.Id,
            adjustment.AccountCode,
            adjustment.AccountName,
            adjustment.AccountType,
            AccrualAmounts.Text4(adjustment.Amount),
            adjustment.UsefulLifeYears);
    }
}
