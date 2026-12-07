// <copyright file="IntragroupDividendDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// An intragroup dividend as the API returns it (Laravel "ConsolidationInputResource" of an "IntragroupDividend").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="GroupId">The group.</param>
/// <param name="PayerTenantId">The member that pays.</param>
/// <param name="ReceiverTenantId">The member that receives.</param>
/// <param name="DividendDate">The date, as yyyy-MM-dd.</param>
/// <param name="Amount">The amount with four decimals.</param>
/// <param name="IncomeAccountId">The dividend income account of the receiver.</param>
/// <param name="EquityAccountId">The equity account of the payer.</param>
public sealed record IntragroupDividendDto(Guid Id, Guid GroupId, Guid PayerTenantId, Guid ReceiverTenantId, string DividendDate, string Amount, Guid IncomeAccountId, Guid EquityAccountId)
{
    /// <summary>
    /// Builds the DTO of a dividend.
    /// </summary>
    /// <param name="dividend">The dividend.</param>
    /// <returns>The DTO.</returns>
    public static IntragroupDividendDto From(IntragroupDividend dividend)
    {
        ArgumentNullException.ThrowIfNull(dividend);
        return new IntragroupDividendDto(
            dividend.Id,
            dividend.GroupId,
            dividend.PayerTenantId,
            dividend.ReceiverTenantId,
            LedgerDateFormat.Day(dividend.DividendDate),
            ConsolidationNumbers.Text(dividend.Amount),
            dividend.IncomeAccountId,
            dividend.EquityAccountId);
    }
}
