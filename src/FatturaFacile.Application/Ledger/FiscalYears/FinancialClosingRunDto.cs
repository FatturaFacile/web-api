// <copyright file="FinancialClosingRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.FiscalYears;

/// <summary>
/// The closing run of a fiscal year as the close endpoint returns it (Laravel "FinancialClosingRun" model).
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="CompanyId">The company.</param>
/// <param name="FiscalPeriodId">The period the closing entries were posted in.</param>
/// <param name="ClosingType">The closing type.</param>
/// <param name="Status">The status.</param>
/// <param name="ClosingJournalId">The closing journal, if any.</param>
/// <param name="RetainedEarningsJournalId">The journal that moved the result to retained earnings, if the year had a result.</param>
/// <param name="NetIncomeAmount">The result of the year with four decimals (the "decimal:4" cast of Laravel).</param>
/// <param name="ExecutedBy">The user who closed the year.</param>
/// <param name="ExecutedAt">The instant of the closing, ISO 8601.</param>
public sealed record FinancialClosingRunDto(
    Guid Id,
    Guid? TenantId,
    Guid? CompanyId,
    Guid FiscalPeriodId,
    string ClosingType,
    string Status,
    Guid? ClosingJournalId,
    Guid? RetainedEarningsJournalId,
    string NetIncomeAmount,
    Guid ExecutedBy,
    string? ExecutedAt)
{
    /// <summary>
    /// Builds the DTO of a run.
    /// </summary>
    /// <param name="run">The run.</param>
    /// <returns>The DTO.</returns>
    public static FinancialClosingRunDto From(FinancialClosingRun run)
    {
        ArgumentNullException.ThrowIfNull(run);
        return new FinancialClosingRunDto(
            run.Id,
            run.TenantId,
            run.CompanyId,
            run.FiscalPeriodId,
            run.ClosingType,
            run.Status,
            run.ClosingJournalId,
            run.RetainedEarningsJournalId,
            run.NetIncomeAmount.ToString("0.0000", CultureInfo.InvariantCulture),
            run.ExecutedBy,
            LedgerDateFormat.Instant(run.ExecutedAt));
    }
}
