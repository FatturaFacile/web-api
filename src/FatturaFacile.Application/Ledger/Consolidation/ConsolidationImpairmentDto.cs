// <copyright file="ConsolidationImpairmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// A goodwill impairment of an acquisition as the API returns it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="FiscalYear">The fiscal year.</param>
/// <param name="Amount">The amount written off, with four decimals.</param>
public sealed record ConsolidationImpairmentDto(Guid Id, int FiscalYear, string Amount)
{
    /// <summary>
    /// Builds the DTO of an impairment.
    /// </summary>
    /// <param name="impairment">The impairment.</param>
    /// <returns>The DTO.</returns>
    public static ConsolidationImpairmentDto From(ConsolidationGoodwillImpairment impairment)
    {
        ArgumentNullException.ThrowIfNull(impairment);
        return new ConsolidationImpairmentDto(impairment.Id, impairment.FiscalYear, AccrualAmounts.Text4(impairment.Amount));
    }
}
