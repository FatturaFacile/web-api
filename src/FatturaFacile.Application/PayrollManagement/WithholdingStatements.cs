// <copyright file="WithholdingStatements.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Builds the withholding tax statements of the final payslips and finds the closed ones.</summary>
/// <param name="filings">The collector of the final payslips.</param>
/// <param name="statements">The closed statements.</param>
public sealed class WithholdingStatements(PayrollFilings filings, IRepository<PayrollWithholdingStatement> statements)
{
    /// <summary>Gets the closed statement of a period and canton.</summary>
    /// <param name="year">The year.</param>
    /// <param name="periodType">The type of the period.</param>
    /// <param name="period">The number of the period.</param>
    /// <param name="canton">The canton.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statement, or null while the period is open.</returns>
    public async Task<PayrollWithholdingStatement?> FindClosedAsync(int year, string periodType, int period, string canton, CancellationToken cancellationToken) =>
        (await statements.ListAsync(s => s.Year == year && s.PeriodType == periodType && s.Period == period && s.Canton == canton, cancellationToken).ConfigureAwait(false)).FirstOrDefault();

    /// <summary>Builds the statement of a period from the final payslips.</summary>
    /// <param name="year">The year.</param>
    /// <param name="periodType">The type of the period.</param>
    /// <param name="period">The number of the period.</param>
    /// <param name="canton">The canton (null for all the cantons).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statement.</returns>
    public async Task<WithholdingStatementDto> BuildAsync(int year, string periodType, int period, string? canton, CancellationToken cancellationToken)
    {
        var (first, last) = PayrollWithholdingPeriodTypes.Months(periodType, period);
        var rows = await filings.CollectAsync(year, first, last, canton, cancellationToken).ConfigureAwait(false);
        var closed = canton is null ? null : await FindClosedAsync(year, periodType, period, canton, cancellationToken).ConfigureAwait(false);
        return new WithholdingStatementDto
        {
            Id = closed?.Id,
            Year = year,
            PeriodType = periodType,
            Period = period,
            Canton = canton,
            Status = closed?.Status ?? WithholdingStatementDto.Open,
            ClosedAt = closed?.ClosedAt,
            Employees = rows,
            TotalGrossSalary = FrontierDecimals.Money(rows.Sum(r => PayrollFilings.Number(r.GrossSalary))),
            TotalWithholdingTaxBasis = FrontierDecimals.Money(rows.Sum(r => PayrollFilings.Number(r.WithholdingTaxBasis))),
            TotalWithholdingTax = FrontierDecimals.Money(rows.Sum(r => PayrollFilings.Number(r.WithholdingTax))),
        };
    }
}
