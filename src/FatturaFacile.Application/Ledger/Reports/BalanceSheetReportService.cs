// <copyright file="BalanceSheetReportService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// Builds the balance sheet (Laravel "LedgerReportService::balanceSheet") from every posting up to the date, closing journals included.
/// The income statement accounts that the year-end entries did not close yet form the current result, so that the sheet balances.
/// </summary>
/// <param name="reader">The postings reader.</param>
/// <param name="scales">The presentation currency resolver.</param>
public sealed class BalanceSheetReportService(LedgerReportReader reader, PresentationScaleResolver scales)
{
    private static readonly string[] Assets = [LedgerAccountTypes.Asset, LedgerAccountTypes.Wip];
    private static readonly string[] Liabilities = [LedgerAccountTypes.Liability];
    private static readonly string[] Equity = [LedgerAccountTypes.Equity];
    private static readonly string[] Income = [LedgerAccountTypes.Revenue, LedgerAccountTypes.Cogs, LedgerAccountTypes.Expense];

    /// <summary>
    /// Lays out a balance sheet from the postings of its accounts: assets, liabilities, equity and the result that is not closed yet.
    /// </summary>
    /// <param name="ledgerType">The book.</param>
    /// <param name="scale">The currency the amounts are shown in.</param>
    /// <param name="asOf">The date of the balance sheet.</param>
    /// <param name="compareAsOf">The date to compare with, if any.</param>
    /// <param name="current">The postings of the report.</param>
    /// <param name="compared">The postings of the comparison, or <see langword="null"/> without one.</param>
    /// <returns>The report.</returns>
    public static BalanceSheetReportDto Compose(string ledgerType, PresentationScale scale, DateOnly asOf, DateOnly? compareAsOf, IReadOnlyList<AccountMovement> current, IReadOnlyList<AccountMovement>? compared)
    {
        ArgumentNullException.ThrowIfNull(ledgerType);
        ArgumentNullException.ThrowIfNull(scale);
        ArgumentNullException.ThrowIfNull(current);
        var assets = StatementSections.Build(current, compared, Assets, creditNormal: false, scale);
        var liabilities = StatementSections.Build(current, compared, Liabilities, creditNormal: true, scale);
        var equity = StatementSections.Build(current, compared, Equity, creditNormal: true, scale);
        var result = StatementSections.Total(current, Income, creditNormal: true);
        var totalAssets = StatementSections.Total(current, Assets, creditNormal: false);
        var totalClaims = StatementSections.Total(current, Liabilities, creditNormal: true) + StatementSections.Total(current, Equity, creditNormal: true) + result;
        var compareResult = compared is null ? 0m : StatementSections.Total(compared, Income, creditNormal: true);
        var compareAssets = compared is null ? 0m : StatementSections.Total(compared, Assets, creditNormal: false);
        var compareClaims = compared is null
            ? 0m
            : StatementSections.Total(compared, Liabilities, creditNormal: true) + StatementSections.Total(compared, Equity, creditNormal: true) + compareResult;
        return new BalanceSheetReportDto(
            ledgerType,
            scale.Accounting,
            scale.Currency,
            scale.RateText,
            LedgerDateFormat.Day(asOf),
            compareAsOf is { } compareDate ? LedgerDateFormat.Day(compareDate) : null,
            assets,
            liabilities,
            equity,
            scale.Text(result),
            compared is null ? null : scale.Text(compareResult),
            scale.Text(totalAssets),
            scale.Text(totalClaims),
            compared is null ? null : scale.Text(compareAssets),
            compared is null ? null : scale.Text(compareClaims),
            decimal.Round(totalAssets - totalClaims, 2, MidpointRounding.AwayFromZero) == 0m);
    }

    /// <summary>
    /// Builds the balance sheet.
    /// </summary>
    /// <param name="asOf">The date of the balance sheet.</param>
    /// <param name="compareAsOf">The date to compare with, if any.</param>
    /// <param name="presentationCurrency">The currency the amounts are translated into, if any.</param>
    /// <param name="ledger">The book.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    public async Task<BalanceSheetReportDto> BuildAsync(DateOnly asOf, DateOnly? compareAsOf, string? presentationCurrency, string? ledger, CancellationToken cancellationToken)
    {
        var filter = ReportFilter.From(ledger, costCenterId: null, profitCenterId: null, projectId: null);
        var scale = await scales.ResolveAsync(presentationCurrency, asOf, cancellationToken).ConfigureAwait(false);
        var current = await reader.MovementsAsync(first: null, asOf, filter, excludeClosing: false, cancellationToken).ConfigureAwait(false);
        var compared = compareAsOf is { } date
            ? await reader.MovementsAsync(first: null, date, filter, excludeClosing: false, cancellationToken).ConfigureAwait(false)
            : null;
        return Compose(filter.LedgerType, scale, asOf, compareAsOf, current, compared);
    }
}
