// <copyright file="TrialBalanceReportService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// Builds the trial balance (Laravel "LedgerReportService::trialBalance"). The movements of a range leave out the closing journals (the
/// figures before the year-end entries); the opening balance of an account is built from every earlier posting, closing journals
/// included.
/// </summary>
/// <param name="reader">The postings reader.</param>
/// <param name="scales">The presentation currency resolver.</param>
public sealed class TrialBalanceReportService(LedgerReportReader reader, PresentationScaleResolver scales)
{
    /// <summary>
    /// The four-column layout: movements and balances.
    /// </summary>
    public const int FourColumns = 4;

    /// <summary>
    /// The two-column layout: balances only.
    /// </summary>
    public const int TwoColumns = 2;

    /// <summary>
    /// Builds the trial balance.
    /// </summary>
    /// <param name="query">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    public Task<TrialBalanceReportDto> BuildAsync(ILedgerRangeReport query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        return BuildCoreAsync(query, cancellationToken);
    }

    private async Task<TrialBalanceSectionDto> SectionAsync(DateOnly from, DateOnly to, ReportFilter filter, bool twoColumns, PresentationScale scale, CancellationToken cancellationToken)
    {
        var opening = from > DateOnly.MinValue
            ? await reader.MovementsAsync(first: null, from.AddDays(-1), filter, excludeClosing: false, cancellationToken).ConfigureAwait(false)
            : [];
        var period = await reader.MovementsAsync(from, to, filter, excludeClosing: true, cancellationToken).ConfigureAwait(false);
        return TrialBalanceCalculator.Build(from, to, opening, period, twoColumns, scale);
    }

    private async Task<TrialBalanceReportDto> BuildCoreAsync(ILedgerRangeReport query, CancellationToken cancellationToken)
    {
        var from = query.From!.Value;
        var to = query.To!.Value;
        var filter = ReportFilter.From(query.Ledger, query.CostCenterId, query.ProfitCenterId, query.ProjectId);
        var twoColumns = query.Columns == TwoColumns;
        var scale = await scales.ResolveAsync(query.PresentationCurrency, to, cancellationToken).ConfigureAwait(false);
        var current = await SectionAsync(from, to, filter, twoColumns, scale, cancellationToken).ConfigureAwait(false);
        var comparison = query.CompareFrom is { } compareFrom && query.CompareTo is { } compareTo
            ? await SectionAsync(compareFrom, compareTo, filter, twoColumns, scale, cancellationToken).ConfigureAwait(false)
            : null;
        return new TrialBalanceReportDto(
            filter.LedgerType,
            scale.Accounting,
            scale.Currency,
            scale.RateText,
            twoColumns ? TwoColumns : FourColumns,
            current.From,
            current.To,
            current.Rows,
            current.Totals,
            string.Equals(current.Totals.BalanceDebit, current.Totals.BalanceCredit, StringComparison.Ordinal),
            comparison);
    }
}
