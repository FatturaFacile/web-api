// <copyright file="IncomeStatementReportService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// Builds the income statement (Laravel "LedgerReportService::incomeStatement") from the postings of the revenue, cost of goods sold and
/// expense accounts, without the closing journals.
/// </summary>
/// <param name="reader">The postings reader.</param>
/// <param name="scales">The presentation currency resolver.</param>
public sealed class IncomeStatementReportService(LedgerReportReader reader, PresentationScaleResolver scales)
{
    private static readonly string[] Revenue = [LedgerAccountTypes.Revenue];
    private static readonly string[] CostOfGoodsSold = [LedgerAccountTypes.Cogs];
    private static readonly string[] Expenses = [LedgerAccountTypes.Expense];

    /// <summary>
    /// Lays out an income statement from the postings of its accounts: revenue, cost of goods sold, expenses, gross profit and net income.
    /// </summary>
    /// <param name="ledgerType">The book.</param>
    /// <param name="scale">The currency the amounts are shown in.</param>
    /// <param name="from">The first day of the report.</param>
    /// <param name="to">The last day of the report.</param>
    /// <param name="compareFrom">The first day of the comparison, if any.</param>
    /// <param name="compareTo">The last day of the comparison, if any.</param>
    /// <param name="current">The postings of the report.</param>
    /// <param name="compared">The postings of the comparison, or <see langword="null"/> without one.</param>
    /// <returns>The report.</returns>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The book, the scale, the two ranges and the postings of the two ranges lay out one report.")]
    public static IncomeStatementReportDto Compose(string ledgerType, PresentationScale scale, DateOnly from, DateOnly to, DateOnly? compareFrom, DateOnly? compareTo, IReadOnlyList<AccountMovement> current, IReadOnlyList<AccountMovement>? compared)
    {
        ArgumentNullException.ThrowIfNull(ledgerType);
        ArgumentNullException.ThrowIfNull(scale);
        ArgumentNullException.ThrowIfNull(current);
        var gross = Profit(current, scale, out var net);
        string? compareGross = null;
        string? compareNet = null;
        if (compared is not null)
        {
            compareGross = Profit(compared, scale, out var netOfComparison);
            compareNet = netOfComparison;
        }

        return new IncomeStatementReportDto(
            ledgerType,
            scale.Accounting,
            scale.Currency,
            scale.RateText,
            LedgerDateFormat.Day(from),
            LedgerDateFormat.Day(to),
            compareFrom is { } compareFromDate ? LedgerDateFormat.Day(compareFromDate) : null,
            compareTo is { } compareToDate ? LedgerDateFormat.Day(compareToDate) : null,
            StatementSections.Build(current, compared, Revenue, creditNormal: true, scale),
            StatementSections.Build(current, compared, CostOfGoodsSold, creditNormal: false, scale),
            StatementSections.Build(current, compared, Expenses, creditNormal: false, scale),
            gross,
            net,
            compareGross,
            compareNet);
    }

    /// <summary>
    /// Builds the income statement.
    /// </summary>
    /// <param name="query">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    public Task<IncomeStatementReportDto> BuildAsync(ILedgerRangeReport query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        return BuildCoreAsync(query, cancellationToken);
    }

    private static string Profit(IReadOnlyList<AccountMovement> movements, PresentationScale scale, out string net)
    {
        var revenue = StatementSections.Total(movements, Revenue, creditNormal: true);
        var gross = revenue - StatementSections.Total(movements, CostOfGoodsSold, creditNormal: false);
        net = scale.Text(gross - StatementSections.Total(movements, Expenses, creditNormal: false));
        return scale.Text(gross);
    }

    private async Task<IncomeStatementReportDto> BuildCoreAsync(ILedgerRangeReport query, CancellationToken cancellationToken)
    {
        var from = query.From!.Value;
        var to = query.To!.Value;
        var filter = ReportFilter.From(query.Ledger, query.CostCenterId, query.ProfitCenterId, query.ProjectId);
        var scale = await scales.ResolveAsync(query.PresentationCurrency, to, cancellationToken).ConfigureAwait(false);
        var current = await reader.MovementsAsync(from, to, filter, excludeClosing: true, cancellationToken).ConfigureAwait(false);
        var comparing = query.CompareFrom is not null && query.CompareTo is not null;
        var compared = comparing
            ? await reader.MovementsAsync(query.CompareFrom, query.CompareTo, filter, excludeClosing: true, cancellationToken).ConfigureAwait(false)
            : null;
        return Compose(filter.LedgerType, scale, from, to, query.CompareFrom, query.CompareTo, current, compared);
    }
}
