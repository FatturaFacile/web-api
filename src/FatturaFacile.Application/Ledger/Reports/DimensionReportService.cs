// <copyright file="DimensionReportService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Accruals;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// Builds the income statement by analysis dimension (Laravel "LedgerReportService::dimensionAnalysis"): per cost center, profit
/// center or project, the revenue, the costs and the result of the statutory book without closing journals. Postings without a value of
/// the dimension are left out. A project has no repository here, so its row carries no code and name.
/// </summary>
/// <param name="reader">The postings reader.</param>
/// <param name="costCenters">The cost center repository.</param>
/// <param name="profitCenters">The profit center repository.</param>
/// <param name="currency">The accounting currency.</param>
public sealed class DimensionReportService(
    LedgerReportReader reader,
    IRepository<CostCenter> costCenters,
    IRepository<ProfitCenter> profitCenters,
    AccountingCurrency currency)
{
    /// <summary>
    /// Builds the report.
    /// </summary>
    /// <param name="dimension">The dimension, see <see cref="ReportDimensions"/>.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    public Task<DimensionReportDto> BuildAsync(string dimension, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dimension);
        return BuildCoreAsync(dimension, from, to, cancellationToken);
    }

    private async Task<Dictionary<Guid, (string? Code, string? Name)>> NamesAsync(string dimension, IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken) =>
        ids.Count == 0 ? [] : await NamesOfAsync(dimension, ids, cancellationToken).ConfigureAwait(false);

    private async Task<Dictionary<Guid, (string? Code, string? Name)>> NamesOfAsync(string dimension, IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken) =>
        dimension switch
        {
            ReportDimensions.CostCenter => (await costCenters.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false))
                .ToDictionary(c => c.Id, c => ((string?)c.Code, (string?)c.Name)),
            ReportDimensions.ProfitCenter => (await profitCenters.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false))
                .ToDictionary(c => c.Id, c => ((string?)c.Code, (string?)c.Name)),
            _ => [],
        };

    private async Task<DimensionReportDto> BuildCoreAsync(string dimension, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var movements = await reader.DimensionMovementsAsync(dimension, from, to, cancellationToken).ConfigureAwait(false);
        var names = await NamesAsync(dimension, [.. movements.Select(m => m.DimensionId).Distinct()], cancellationToken).ConfigureAwait(false);
        var results = movements
            .GroupBy(m => m.DimensionId)
            .Select(g => (
                Id: g.Key,
                Revenue: g.Where(m => string.Equals(m.AccountType, LedgerAccountTypes.Revenue, StringComparison.Ordinal)).Sum(m => m.Credit - m.Debit),
                Expenses: g.Where(m => !string.Equals(m.AccountType, LedgerAccountTypes.Revenue, StringComparison.Ordinal)).Sum(m => m.Debit - m.Credit)))
            .OrderByDescending(r => r.Revenue)
            .ThenBy(r => names.GetValueOrDefault(r.Id).Code, StringComparer.Ordinal)
            .ThenBy(r => r.Id)
            .ToList();
        var rows = results
            .ConvertAll(r => new DimensionReportRowDto(
                r.Id,
                names.GetValueOrDefault(r.Id).Code,
                names.GetValueOrDefault(r.Id).Name,
                AccrualAmounts.Text4(r.Revenue),
                AccrualAmounts.Text4(r.Expenses),
                AccrualAmounts.Text4(r.Revenue - r.Expenses)));
        var revenue = results.Sum(r => r.Revenue);
        var expenses = results.Sum(r => r.Expenses);
        var code = await currency.CodeAsync(cancellationToken).ConfigureAwait(false);
        return new DimensionReportDto(
            dimension,
            code,
            LedgerDateFormat.Day(from),
            LedgerDateFormat.Day(to),
            rows,
            new DimensionReportTotalsDto(AccrualAmounts.Text4(revenue), AccrualAmounts.Text4(expenses), AccrualAmounts.Text4(revenue - expenses)));
    }
}
