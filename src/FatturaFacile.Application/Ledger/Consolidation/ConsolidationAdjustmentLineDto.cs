// <copyright file="ConsolidationAdjustmentLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// A line of a consolidation adjustment as the API returns it (Laravel "ConsolidationRunResource", adjustment lines).
/// </summary>
/// <param name="EntityTenantId">The member the line is about, if any.</param>
/// <param name="AccountCode">The account code in the group chart.</param>
/// <param name="AccountName">The account name.</param>
/// <param name="AccountType">The account type.</param>
/// <param name="Debit">The debit with four decimals.</param>
/// <param name="Credit">The credit with four decimals.</param>
public sealed record ConsolidationAdjustmentLineDto(Guid? EntityTenantId, string AccountCode, string AccountName, string AccountType, string Debit, string Credit)
{
    /// <summary>
    /// Builds the DTO of a line.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <returns>The DTO.</returns>
    public static ConsolidationAdjustmentLineDto From(ConsolidationAdjustmentLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return new ConsolidationAdjustmentLineDto(line.EntityTenantId, line.AccountCode, line.AccountName, line.AccountType, ConsolidationNumbers.Text(line.Debit), ConsolidationNumbers.Text(line.Credit));
    }
}
